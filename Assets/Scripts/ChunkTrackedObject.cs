using UnityEngine;

// Attached to every deterministically-spawned base-decor prop (see
// instantiatedecor.SpawnDecorRule). Reports its own removal - ammo box picked
// up, decor destroyed some other way - so this exact slot is skipped next
// time its chunk is regenerated from its seed. Does NOT report when its whole
// chunk is being unloaded on purpose (ChunkPersistence.IsUnloading) - that's
// just freeing memory, the seed will reproduce it again on reload.
public class ChunkTrackedObject : MonoBehaviour
{
    public string chunkKey;
    public int deterministicIndex;

    void OnDestroy()
    {
        if (!ChunkPersistence.IsUnloading)
        {
            ChunkPersistence.MarkRemoved(chunkKey, deterministicIndex);
        }
    }
}
