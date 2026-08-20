using UnityEngine;
using System.IO;
using System.Collections.Generic;

// Each door's generated interior is created once (first visit) and then
// reused for the rest of that player's game. Only a small int seed per door
// is written to disk - the layout itself is never serialized, it's
// regenerated deterministically from the seed via InteriorGenerator.
public static class InteriorInstanceRegistry
{
    static Transform container;
    static readonly Dictionary<string, GameObject> liveInteriors = new Dictionary<string, GameObject>();
    static Dictionary<string, int> seeds;

    static string SeedsPath => Path.Combine(Application.persistentDataPath, "DoorSeeds.json");

    public static GameObject GetOrCreate(string doorId, InteriorKind kind)
    {
        EnsureLoaded();

        if (liveInteriors.TryGetValue(doorId, out GameObject cached) && cached != null)
        {
            return cached;
        }

        if (!seeds.TryGetValue(doorId, out int seed))
        {
            seed = Random.Range(int.MinValue, int.MaxValue);
            seeds[doorId] = seed;
            SaveSeeds();
        }

        GameObject interior = InteriorGenerator.Generate(kind, seed, doorId, GetContainer());
        liveInteriors[doorId] = interior;
        return interior;
    }

    static Transform GetContainer()
    {
        if (container == null)
        {
            GameObject go = new GameObject("GeneratedInteriors");
            Object.DontDestroyOnLoad(go);
            container = go.transform;
        }
        return container;
    }

    static void EnsureLoaded()
    {
        if (seeds != null)
            return;

        seeds = new Dictionary<string, int>();
        if (File.Exists(SeedsPath))
        {
            string json = File.ReadAllText(SeedsPath);
            DoorSeedList list = JsonUtility.FromJson<DoorSeedList>(json);
            if (list != null)
            {
                foreach (DoorSeedEntry entry in list.entries)
                {
                    seeds[entry.doorId] = entry.seed;
                }
            }
        }
    }

    static void SaveSeeds()
    {
        DoorSeedList list = new DoorSeedList();
        foreach (KeyValuePair<string, int> pair in seeds)
        {
            list.entries.Add(new DoorSeedEntry { doorId = pair.Key, seed = pair.Value });
        }
        File.WriteAllText(SeedsPath, JsonUtility.ToJson(list));
    }

    [System.Serializable]
    class DoorSeedEntry
    {
        public string doorId;
        public int seed;
    }

    [System.Serializable]
    class DoorSeedList
    {
        public List<DoorSeedEntry> entries = new List<DoorSeedEntry>();
    }
}
