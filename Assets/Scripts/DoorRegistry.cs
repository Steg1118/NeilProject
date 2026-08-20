using UnityEngine;
using System.Collections.Generic;

// Matches an exterior door to its interior return point (and back) by a shared
// doorId string, set in the Inspector on both doorToScript instances and on the
// interior's InteriorSpawnPoint. In-memory only - lives for the play session.
public static class DoorRegistry
{
    static readonly Dictionary<string, Vector3> exteriorSpawns = new Dictionary<string, Vector3>();
    static readonly Dictionary<string, Vector3> interiorSpawns = new Dictionary<string, Vector3>();

    public static void RegisterExterior(string doorId, Vector3 position)
    {
        exteriorSpawns[doorId] = position;
    }

    public static void RegisterInterior(string doorId, Vector3 position)
    {
        interiorSpawns[doorId] = position;
    }

    public static bool TryGetExterior(string doorId, out Vector3 position)
    {
        return exteriorSpawns.TryGetValue(doorId, out position);
    }

    public static bool TryGetInterior(string doorId, out Vector3 position)
    {
        return interiorSpawns.TryGetValue(doorId, out position);
    }
}
