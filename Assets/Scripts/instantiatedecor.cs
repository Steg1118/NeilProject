using UnityEngine;
using System.Collections.Generic;
using System.Globalization;

// Streams the infinite overworld in and out around the player, one square
// chunk at a time. A chunk's base decor is regenerated deterministically from
// its seed (ChunkSeedRegistry) - cheap, so it's fine to throw away and redo -
// but anything the player actually changed (an ammo box picked up, an enemy
// killed) is layered on top via ChunkPersistence, since no formula can
// reproduce that. Chunks outside loadRingRadius of the player's current chunk
// are unloaded so memory stays bounded despite the world being infinite.
public class instantiatedecor : MonoBehaviour
{
    public float spawnRadius;
    public GameObject player;
    public LayerMask hitlayers;

    // One asset per biome (see ChunkKind.cs) - a chunk deterministically
    // (seeded) picks one of these and spawns its decor list.
    public List<ChunkKind> chunkKinds = new List<ChunkKind>();

    // Extra buffer added on top of the camera's actual visible radius (see
    // CameraVisibility) when excluding spawn positions - nothing spawns
    // in view, so a fresh chunk never visibly pops something in in front
    // of you. Tune this if you want more breathing room than the camera
    // alone accounts for.
    public float extraSpawnMargin = 4f;

    // Chunks within this many chunk-widths of the player's current chunk stay
    // loaded (1 = the current chunk plus its ring of 8 neighbors); anything
    // further is unloaded.
    public int loadRingRadius = 1;

    Camera cam;
    readonly Dictionary<string, GameObject> loadedChunks = new Dictionary<string, GameObject>();
    readonly Dictionary<string, GameObject> dynamicPrefabsByName = new Dictionary<string, GameObject>();

    const int MaxPlacementAttempts = 8;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        cam = Camera.main;
        if (spawnRadius < 30)
        {
            spawnRadius = 30;
        }

        // instantiateOvertime siblings already hold direct references to every
        // dynamic prefab (ammo, enemies) - reuse those instead of a second,
        // separately-maintained list (or a Resources folder, which the prefabs
        // here deliberately aren't in).
        foreach (instantiateOvertime overtime in GetComponents<instantiateOvertime>())
        {
            foreach (GameObject prefab in overtime.decors)
            {
                if (prefab != null && !dynamicPrefabsByName.ContainsKey(prefab.name))
                {
                    dynamicPrefabsByName[prefab.name] = prefab;
                }
            }
        }

        RefreshLoadedChunks();
    }

    void Update()
    {
        RefreshLoadedChunks();
    }

    public GameObject GetDynamicPrefab(string prefabName)
    {
        dynamicPrefabsByName.TryGetValue(prefabName, out GameObject prefab);
        return prefab;
    }

    // Reparents a freshly-spawned dynamic (non-deterministic) object under
    // whichever currently-loaded chunk contains it, so that chunk unloading
    // captures & despawns it and reloading respawns it from the captured
    // record. Called by instantiateOvertime right after it instantiates one.
    public void RegisterDynamicObject(GameObject go, string prefabName)
    {
        string key = ChunkKeyFor(go.transform.position);
        if (!loadedChunks.TryGetValue(key, out GameObject root))
        {
            // Not inside a currently-loaded chunk (edge case at a load
            // boundary) - leave it be, just not chunk-persisted this time.
            return;
        }

        go.transform.SetParent(root.transform, true);
        ChunkDynamicObject marker = go.GetComponent<ChunkDynamicObject>();
        if (marker == null)
        {
            marker = go.AddComponent<ChunkDynamicObject>();
        }
        marker.prefabName = prefabName;
    }

    Vector3 ChunkCenterFor(Vector3 worldPos)
    {
        float size = spawnRadius * 2f;
        float x = Mathf.Floor(worldPos.x / size) * size + spawnRadius;
        float y = Mathf.Floor(worldPos.y / size) * size + spawnRadius;
        return new Vector3(x, y, 0f);
    }

    string ChunkKeyFor(Vector3 worldPos)
    {
        return KeyFor(ChunkCenterFor(worldPos));
    }

    static string KeyFor(Vector3 chunkCenter)
    {
        int x = Mathf.RoundToInt(chunkCenter.x);
        int y = Mathf.RoundToInt(chunkCenter.y);
        return x.ToString(CultureInfo.InvariantCulture) + "," + y.ToString(CultureInfo.InvariantCulture);
    }

    void RefreshLoadedChunks()
    {
        if (player == null || chunkKinds.Count == 0)
        {
            return;
        }

        Vector3 centerChunk = ChunkCenterFor(player.transform.position);
        float size = spawnRadius * 2f;

        HashSet<string> shouldBeLoaded = new HashSet<string>();
        for (int dx = -loadRingRadius; dx <= loadRingRadius; dx++)
        {
            for (int dy = -loadRingRadius; dy <= loadRingRadius; dy++)
            {
                Vector3 c = centerChunk + new Vector3(dx * size, dy * size, 0f);
                string key = KeyFor(c);
                shouldBeLoaded.Add(key);
                if (!loadedChunks.ContainsKey(key))
                {
                    LoadChunk(key, c);
                }
            }
        }

        List<string> toUnload = null;
        foreach (KeyValuePair<string, GameObject> pair in loadedChunks)
        {
            if (!shouldBeLoaded.Contains(pair.Key))
            {
                (toUnload ??= new List<string>()).Add(pair.Key);
            }
        }

        if (toUnload != null)
        {
            foreach (string key in toUnload)
            {
                UnloadChunk(key);
            }
        }
    }

    void LoadChunk(string key, Vector3 chunkCenter)
    {
        // Same seed always produces the same base layout - including which
        // biome gets picked below - regardless of what else is going on in
        // the game (isolate the global Random stream).
        Random.State savedState = Random.state;
        Random.InitState(ChunkSeedRegistry.GetOrCreateSeed(chunkCenter));

        GameObject root = new GameObject("Chunk_" + key);
        root.transform.SetParent(transform, false);
        loadedChunks[key] = root;

        ChunkKind kind = chunkKinds[Random.Range(0, chunkKinds.Count)];
        Vector2 playerPos = player.transform.position;
        float safeRadius = CameraVisibility.GetHalfDiagonalExtent(cam, Mathf.Abs(cam.transform.position.z - player.transform.position.z)) + extraSpawnMargin;

        int deterministicIndex = 0;
        foreach (PropSpawnRule rule in kind.decor)
        {
            SpawnDecorRule(rule, chunkCenter, key, root.transform, playerPos, safeRadius, ref deterministicIndex);
        }

        Random.state = savedState;

        RestoreDynamicObjects(key, root.transform);
    }

    void SpawnDecorRule(PropSpawnRule rule, Vector3 chunkCenter, string chunkKey, Transform parent, Vector2 playerPos, float safeRadius, ref int deterministicIndex)
    {
        if (Random.Range(0, 100f) >= rule.spawnChance)
        {
            return;
        }

        int count = Random.Range(rule.minCount, rule.maxCount + 1);
        for (int i = 0; i < count; i++)
        {
            bool placed = false;
            Vector2 spawnPos = Vector2.zero;
            for (int attempt = 0; attempt < MaxPlacementAttempts; attempt++)
            {
                Vector2 candidate = new Vector2(chunkCenter.x, chunkCenter.y) + new Vector2(Random.Range(-spawnRadius, spawnRadius), Random.Range(-spawnRadius, spawnRadius));

                if (Vector2.Distance(candidate, playerPos) < safeRadius)
                {
                    continue;
                }

                if (Physics2D.OverlapCircle(candidate, rule.overlapRadius, hitlayers) == null)
                {
                    spawnPos = candidate;
                    placed = true;
                    break;
                }
            }

            // The RNG draw above always happens, win or lose, so later slots
            // in this chunk stay lined up with any previous generation - only
            // the final Instantiate is skipped for an already-removed slot.
            // (A removed slot's collider is also skipped, so a later slot's
            // overlap check could in rare cases place slightly differently
            // than the original generation - a minor, purely cosmetic drift.)
            int myIndex = deterministicIndex++;
            if (placed && !ChunkPersistence.IsRemoved(chunkKey, myIndex))
            {
                GameObject spawned = Instantiate(rule.prefab, spawnPos, rule.prefab.transform.rotation, parent);
                ChunkTrackedObject tracked = spawned.AddComponent<ChunkTrackedObject>();
                tracked.chunkKey = chunkKey;
                tracked.deterministicIndex = myIndex;
            }
        }
    }

    void RestoreDynamicObjects(string chunkKey, Transform parent)
    {
        List<DynamicObjectRecord> records = ChunkPersistence.PopDynamicObjects(chunkKey);
        foreach (DynamicObjectRecord record in records)
        {
            GameObject prefab = GetDynamicPrefab(record.prefabName);
            if (prefab == null)
            {
                continue;
            }

            GameObject go = Instantiate(prefab, record.position, prefab.transform.rotation, parent);
            ChunkDynamicObject marker = go.AddComponent<ChunkDynamicObject>();
            marker.prefabName = record.prefabName;

            if (record.isDead)
            {
                enemybehavior eb = go.GetComponent<enemybehavior>();
                if (eb != null)
                {
                    eb.spawnAsDead = true;
                }
            }
        }
    }

    void UnloadChunk(string key)
    {
        if (!loadedChunks.TryGetValue(key, out GameObject root) || root == null)
        {
            loadedChunks.Remove(key);
            return;
        }

        foreach (ChunkDynamicObject dyn in root.GetComponentsInChildren<ChunkDynamicObject>(true))
        {
            bool isDead = false;
            enemybehavior eb = dyn.GetComponent<enemybehavior>();
            if (eb != null)
            {
                isDead = eb.IsDead;
            }

            ChunkPersistence.RecordDynamicObject(key, new DynamicObjectRecord
            {
                prefabName = dyn.prefabName,
                position = dyn.transform.position,
                isDead = isDead
            });
        }
        ChunkPersistence.Flush();

        // DestroyImmediate (not Destroy) so OnDestroy on every ChunkTrackedObject
        // child runs synchronously inside the IsUnloading window below - Destroy
        // defers OnDestroy to end-of-frame, by which point the flag would
        // already be back to false and every child would wrongly report itself
        // as "removed".
        ChunkPersistence.IsUnloading = true;
        DestroyImmediate(root);
        ChunkPersistence.IsUnloading = false;

        loadedChunks.Remove(key);
    }
}
