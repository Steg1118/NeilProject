using UnityEngine;

// Marker placed by InteriorGenerator just inside a generated interior's exit
// door. Registration into DoorRegistry is done explicitly by the generator
// (not in Awake) since doorId is only set after AddComponent runs.
public class InteriorSpawnPoint : MonoBehaviour
{
    public string doorId;
}
