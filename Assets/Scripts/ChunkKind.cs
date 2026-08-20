using UnityEngine;
using System.Collections.Generic;

// One asset per overworld biome/chunk type - same pattern as InteriorKind.
// instantiatedecor picks from a list of these, so adding a new biome is a
// new asset, not new code (the old hardcoded-to-one-biome setup is gone).
[CreateAssetMenu(menuName = "World/Chunk Kind")]
public class ChunkKind : ScriptableObject
{
    public List<PropSpawnRule> decor = new List<PropSpawnRule>();
}
