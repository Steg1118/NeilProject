using UnityEngine;

// Builds a rectangular room from an InteriorKind + a seed. Same seed always
// produces the same room, regardless of what else is going on in the game,
// because the global Random stream is saved/restored around generation.
public static class InteriorGenerator
{
    const int MaxPlacementAttempts = 8;

    public static GameObject Generate(InteriorKind kind, int seed, string doorId, Transform parent)
    {
        Random.State savedState = Random.state;
        Random.InitState(seed);

        GameObject root = new GameObject("Interior_" + doorId);
        root.transform.SetParent(parent, false);

        int width = Random.Range(kind.widthRange.x, kind.widthRange.y + 1);
        int height = Random.Range(kind.heightRange.x, kind.heightRange.y + 1);
        int doorX = width / 2;

        // One sprite, tiled across the room (matches house1's floor setup -
        // a single sprite in Tiled draw mode - rather than an instance per cell.
        GameObject floor = Instantiate(kind.floorPrefab, root.transform, new Vector3((width - 1) / 2f, (height - 1) / 2f, 0));
        SpriteRenderer floorRenderer = floor.GetComponent<SpriteRenderer>();
        if (floorRenderer != null)
        {
            floorRenderer.size = new Vector2(width, height);
        }

        for (int x = 0; x < width; x++)
        {
            SpawnWallOrDoor(kind, root.transform, doorId, x, 0, x == doorX);
            SpawnWallOrDoor(kind, root.transform, doorId, x, height - 1, false);
        }
        for (int y = 1; y < height - 1; y++)
        {
            Instantiate(kind.wallPrefab, root.transform, new Vector3(0, y, 0));
            Instantiate(kind.wallPrefab, root.transform, new Vector3(width - 1, y, 0));
        }

        GameObject spawnPointGO = new GameObject("InteriorSpawnPoint");
        spawnPointGO.transform.SetParent(root.transform, false);
        spawnPointGO.transform.localPosition = new Vector3(doorX, 1, 0);
        InteriorSpawnPoint spawnPoint = spawnPointGO.AddComponent<InteriorSpawnPoint>();
        spawnPoint.doorId = doorId;
        DoorRegistry.RegisterInterior(doorId, spawnPointGO.transform.position);

        Vector2 spawnLocalPos = new Vector2(doorX, 1);
        foreach (PropSpawnRule rule in kind.props)
        {
            SpawnProps(kind, root.transform, rule, width, height, spawnLocalPos);
        }

        Random.state = savedState;
        return root;
    }

    static void SpawnWallOrDoor(InteriorKind kind, Transform parent, string doorId, int x, int y, bool isDoor)
    {
        if (isDoor)
        {
            GameObject door = Instantiate(kind.exitDoorPrefab, parent, new Vector3(x, y, 0));
            doorToScript doorScript = door.GetComponent<doorToScript>();
            if (doorScript != null)
            {
                doorScript.doorId = doorId;
                doorScript.toInterior = false;
            }
        }
        else
        {
            Instantiate(kind.wallPrefab, parent, new Vector3(x, y, 0));
        }
    }

    static void SpawnProps(InteriorKind kind, Transform parent, PropSpawnRule rule, int width, int height, Vector2 spawnLocalPos)
    {
        if (Random.Range(0, 100f) >= rule.spawnChance)
            return;

        int count = Random.Range(rule.minCount, rule.maxCount + 1);
        for (int i = 0; i < count; i++)
        {
            for (int attempt = 0; attempt < MaxPlacementAttempts; attempt++)
            {
                Vector2 pos = new Vector2(Random.Range(1, width - 1), Random.Range(1, height - 1));
                if (Vector2.Distance(pos, spawnLocalPos) < kind.entrySafeRadius)
                    continue;

                Vector2 worldPos = parent.TransformPoint(pos);
                if (Physics2D.OverlapCircle(worldPos, rule.overlapRadius, kind.hitLayers) == null)
                {
                    Instantiate(rule.prefab, parent, new Vector3(pos.x, pos.y, 0));
                    break;
                }
            }
        }
    }

    static GameObject Instantiate(GameObject prefab, Transform parent, Vector3 localPos)
    {
        GameObject go = Object.Instantiate(prefab, parent);
        go.transform.localPosition = localPos;
        return go;
    }
}
