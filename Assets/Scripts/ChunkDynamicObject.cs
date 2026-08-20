using UnityEngine;

// Marker for objects that aren't part of a chunk's deterministic decor (loose
// ammo drops, enemies from instantiateOvertime) but still belong to whichever
// chunk they're currently standing in. instantiatedecor captures these with
// their live position/state into ChunkPersistence right before their chunk
// unloads (there's no seed formula that can regenerate a corpse's position),
// then respawns them from that record when the chunk loads again.
public class ChunkDynamicObject : MonoBehaviour
{
    public string prefabName;
}
