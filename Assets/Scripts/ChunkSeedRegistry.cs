using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

// Same idea as InteriorInstanceRegistry: each overworld chunk gets a small
// persisted int seed (keyed by its rounded center position) the first time
// it's generated, so revisiting it - even after a full relaunch - reproduces
// the identical decor layout without saving any per-prop position data.
public static class ChunkSeedRegistry
{
    static Dictionary<string, int> seeds;

    static string SeedsPath => Path.Combine(Application.persistentDataPath, "ChunkSeeds.json");

    public static int GetOrCreateSeed(Vector3 chunkCenter)
    {
        EnsureLoaded();

        string key = KeyFor(chunkCenter);
        if (!seeds.TryGetValue(key, out int seed))
        {
            seed = Random.Range(int.MinValue, int.MaxValue);
            seeds[key] = seed;
            Save();
        }
        return seed;
    }

    static string KeyFor(Vector3 chunkCenter)
    {
        int x = Mathf.RoundToInt(chunkCenter.x);
        int y = Mathf.RoundToInt(chunkCenter.y);
        return x.ToString(CultureInfo.InvariantCulture) + "," + y.ToString(CultureInfo.InvariantCulture);
    }

    static void EnsureLoaded()
    {
        if (seeds != null)
            return;

        seeds = new Dictionary<string, int>();
        if (File.Exists(SeedsPath))
        {
            string json = File.ReadAllText(SeedsPath);
            ChunkSeedList list = JsonUtility.FromJson<ChunkSeedList>(json);
            if (list != null)
            {
                foreach (ChunkSeedEntry entry in list.entries)
                {
                    seeds[entry.key] = entry.seed;
                }
            }
        }
    }

    static void Save()
    {
        ChunkSeedList list = new ChunkSeedList();
        foreach (KeyValuePair<string, int> pair in seeds)
        {
            list.entries.Add(new ChunkSeedEntry { key = pair.Key, seed = pair.Value });
        }
        File.WriteAllText(SeedsPath, JsonUtility.ToJson(list));
    }

    [System.Serializable]
    class ChunkSeedEntry
    {
        public string key;
        public int seed;
    }

    [System.Serializable]
    class ChunkSeedList
    {
        public List<ChunkSeedEntry> entries = new List<ChunkSeedEntry>();
    }
}
