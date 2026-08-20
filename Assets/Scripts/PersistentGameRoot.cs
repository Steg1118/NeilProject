using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

// Put this on the Player object in the Game (overworld) scene, with the other
// objects that must survive going in/out of a house (Main Camera, Canvas,
// SaveManager) assigned to extraRoots. Guards against duplicates so re-entering
// the Game scene (e.g. quitting to the menu and playing again) doesn't leave a
// second player alive.
public class PersistentGameRoot : MonoBehaviour
{
    public List<GameObject> extraRoots = new List<GameObject>();

    static PersistentGameRoot instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            // Everything else freshly loaded alongside this duplicate (doors,
            // UI, decor) is still wired to it, not to the surviving original -
            // unload the whole scene as one unit instead of picking off a few
            // objects, so nothing is left with a dangling reference.
            Scene duplicateScene = gameObject.scene;
            if (duplicateScene.IsValid())
            {
                SceneManager.UnloadSceneAsync(duplicateScene);
            }
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        foreach (GameObject root in extraRoots)
        {
            // Objects parented under this one already persist for free; only
            // root-level objects need (and are allowed) their own call.
            if (root != null && root.transform.parent == null)
            {
                DontDestroyOnLoad(root);
            }
        }
    }
}
