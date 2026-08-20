using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

// Persistent (DontDestroyOnLoad) singleton that drives door transitions between
// the overworld and a procedurally generated interior (see
// InteriorInstanceRegistry / InteriorGenerator).
public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    // Interior archetypes save/load needs to be able to resolve a save file's
    // interiorKindName back to an actual asset by (drag these in the
    // Inspector, one entry per InteriorKind asset - House, GasStation, ...).
    // Not a Resources folder on purpose: prefabs/assets in this project
    // deliberately aren't kept there (see InteriorInstanceRegistry's history).
    public List<InteriorKind> knownInteriorKinds = new List<InteriorKind>();

    GameObject activeInterior;

    public bool IsInInterior => activeInterior != null;
    public string CurrentDoorId { get; private set; }
    public InteriorKind CurrentKind { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public InteriorKind FindKindByName(string kindName)
    {
        if (string.IsNullOrEmpty(kindName))
        {
            return null;
        }
        foreach (InteriorKind kind in knownInteriorKinds)
        {
            if (kind != null && kind.name == kindName)
            {
                return kind;
            }
        }
        return null;
    }

    public void EnterInterior(string doorId, InteriorKind kind, string overworldSceneName)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        DoorRegistry.RegisterExterior(doorId, player.transform.position);

        activeInterior = InteriorInstanceRegistry.GetOrCreate(doorId, kind);
        activeInterior.SetActive(true);

        SetSceneActive(overworldSceneName, false);

        if (DoorRegistry.TryGetInterior(doorId, out Vector3 spawnPos))
        {
            player.transform.position = spawnPos;
        }

        CurrentDoorId = doorId;
        CurrentKind = kind;

        Time.timeScale = 1;
    }

    public void ExitInterior(string doorId, string overworldSceneName)
    {
        SetSceneActive(overworldSceneName, true);

        if (activeInterior != null)
        {
            activeInterior.SetActive(false);
            activeInterior = null;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (DoorRegistry.TryGetExterior(doorId, out Vector3 spawnPos))
        {
            player.transform.position = spawnPos;
        }

        CurrentDoorId = null;
        CurrentKind = null;

        Time.timeScale = 1;
    }

    static void SetSceneActive(string sceneName, bool active)
    {
        Scene scene = SceneManager.GetSceneByName(sceneName);
        if (!scene.IsValid())
            return;

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            root.SetActive(active);
        }
    }
}
