using UnityEngine;
using System.IO;
using System.Collections.Generic;

// A chunk's deterministic seed (ChunkSeedRegistry) reproduces its base decor,
// but not anything the player actually changed - an ammo box they picked up,
// an enemy they killed. This layers that mutation state on top: which
// deterministic slots were removed, and full records for non-deterministic
// objects (ammo drops, enemy corpses) that have to be stored verbatim because
// there's no formula to regenerate them from. Written to disk immediately on
// a removal, and once per unload batch for dynamic-object captures.
public static class ChunkPersistence
{
    // True only while instantiatedecor is deliberately tearing down a chunk
    // that's unloading (still fully intact, just leaving memory) - guards
    // ChunkTrackedObject.OnDestroy so that isn't mistaken for a real removal.
    public static bool IsUnloading;

    static Dictionary<string, ChunkMutationEntry> chunks;
    static bool dirty;

    static string FilePath => Path.Combine(Application.persistentDataPath, "ChunkMutations.json");

    public static void MarkRemoved(string chunkKey, int deterministicIndex)
    {
        EnsureLoaded();
        ChunkMutationEntry entry = GetOrCreate(chunkKey);
        if (!entry.removedIndices.Contains(deterministicIndex))
        {
            entry.removedIndices.Add(deterministicIndex);
        }
        dirty = true;
        Flush();
    }

    public static bool IsRemoved(string chunkKey, int deterministicIndex)
    {
        EnsureLoaded();
        return chunks.TryGetValue(chunkKey, out ChunkMutationEntry entry) && entry.removedIndices.Contains(deterministicIndex);
    }

    // Doesn't save immediately - instantiatedecor calls Flush() once after
    // capturing every dynamic object in a chunk it's about to unload.
    public static void RecordDynamicObject(string chunkKey, DynamicObjectRecord record)
    {
        EnsureLoaded();
        GetOrCreate(chunkKey).dynamicObjects.Add(record);
        dirty = true;
    }

    // Returns and clears a chunk's recorded dynamic objects - they're about to
    // be respawned as live GameObjects again, so the persisted copy is stale
    // the moment this is called.
    public static List<DynamicObjectRecord> PopDynamicObjects(string chunkKey)
    {
        EnsureLoaded();
        if (!chunks.TryGetValue(chunkKey, out ChunkMutationEntry entry) || entry.dynamicObjects.Count == 0)
        {
            return EmptyRecords;
        }

        List<DynamicObjectRecord> result = entry.dynamicObjects;
        entry.dynamicObjects = new List<DynamicObjectRecord>();
        dirty = true;
        Flush();
        return result;
    }

    public static void Flush()
    {
        if (!dirty || chunks == null)
        {
            return;
        }

        ChunkMutationList list = new ChunkMutationList();
        foreach (KeyValuePair<string, ChunkMutationEntry> pair in chunks)
        {
            list.entries.Add(pair.Value);
        }
        File.WriteAllText(FilePath, JsonUtility.ToJson(list));
        dirty = false;
    }

    static ChunkMutationEntry GetOrCreate(string chunkKey)
    {
        if (!chunks.TryGetValue(chunkKey, out ChunkMutationEntry entry))
        {
            entry = new ChunkMutationEntry { chunkKey = chunkKey };
            chunks[chunkKey] = entry;
        }
        return entry;
    }

    static void EnsureLoaded()
    {
        if (chunks != null)
        {
            return;
        }

        chunks = new Dictionary<string, ChunkMutationEntry>();
        if (File.Exists(FilePath))
        {
            ChunkMutationList list = JsonUtility.FromJson<ChunkMutationList>(File.ReadAllText(FilePath));
            if (list != null)
            {
                foreach (ChunkMutationEntry entry in list.entries)
                {
                    chunks[entry.chunkKey] = entry;
                }
            }
        }
    }

    static readonly List<DynamicObjectRecord> EmptyRecords = new List<DynamicObjectRecord>();

    [System.Serializable]
    class ChunkMutationEntry
    {
        public string chunkKey;
        public List<int> removedIndices = new List<int>();
        public List<DynamicObjectRecord> dynamicObjects = new List<DynamicObjectRecord>();
    }

    [System.Serializable]
    class ChunkMutationList
    {
        public List<ChunkMutationEntry> entries = new List<ChunkMutationEntry>();
    }
}

// A dynamic (non-deterministic) object worth remembering across a chunk
// unload/reload - currently ammo drops and enemies (see instantiateOvertime /
// ChunkDynamicObject). prefabName is looked up against instantiatedecor's own
// map of the prefabs its instantiateOvertime siblings already reference, so
// nothing new needs a Resources folder.
[System.Serializable]
public class DynamicObjectRecord
{
    public string prefabName;
    public Vector3 position;
    public bool isDead;
}
