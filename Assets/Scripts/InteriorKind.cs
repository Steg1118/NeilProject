using UnityEngine;
using System.Collections.Generic;

// One asset per building archetype (House, GasStation, ...). Adding a new
// archetype is just a new asset with its own prefab palette - no generator
// code changes needed.
[CreateAssetMenu(menuName = "Interiors/Interior Kind")]
public class InteriorKind : ScriptableObject
{
    public Vector2Int widthRange = new Vector2Int(8, 12);
    public Vector2Int heightRange = new Vector2Int(8, 12);
    public GameObject floorPrefab;
    public GameObject wallPrefab;
    public GameObject exitDoorPrefab;
    public LayerMask hitLayers;

    // Nothing spawns within this distance of the entry spawn point, so you
    // never walk in straight into a prop (or, later, an enemy) touching you.
    public float entrySafeRadius = 2.5f;

    public List<PropSpawnRule> props = new List<PropSpawnRule>();
}

[System.Serializable]
public class PropSpawnRule
{
    public GameObject prefab;
    public int minCount;
    public int maxCount;
    public float overlapRadius = 0.5f;
    [Range(0, 100)] public float spawnChance = 100f;
}
