using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif
public class doorToScript : MonoBehaviour
{
    public float shotDistance;
    public LayerMask hitLayers;
    public bool DetectNorth;
    private int dir = 1;
    public Animator anim;
    public bool toInterior;

    // Set this for a plain one-way scene transition (e.g. the opening/title
    // scene's door into "Game") instead of a procedural-interior transition -
    // takes priority over toInterior/interiorKind below when non-empty.
    public string loadSceneName;

    // Entry doors (toInterior == true) generate/reuse an interior of this kind.
    // Return doors (toInterior == false) are placed automatically by
    // InteriorGenerator and don't need this set.
    public InteriorKind interiorKind;

    // Shared with the matching door on the other side (an interior return door
    // placed by the generator) so a transition knows where to place the player.
    public string doorId;
    public string overworldSceneName = "Game";

    void Start()
    {
        anim = gameObject.GetComponent<Animator>();

        // Doors placed by hand keep their Inspector-assigned doorId. Doors
        // that come from a prefab spawned at runtime (e.g. each house inside
        // Village.prefab) can't be hand-assigned a unique id, so derive one
        // from world position instead - stable and reproducible, since the
        // same seeded chunk always places the same prefab at the same spot.
        if (string.IsNullOrEmpty(doorId))
        {
            int x = Mathf.RoundToInt(transform.position.x);
            int y = Mathf.RoundToInt(transform.position.y);
            doorId = gameObject.name + "_" + x + "_" + y;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (DetectNorth)
        {
            dir = 1;
        }
        else
        {
            dir = -1;
        }

        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x,transform.position.y), dir * Vector2.up, shotDistance, hitLayers);

        Debug.DrawRay(new Vector2(transform.position.x, transform.position.y), dir * Vector2.up, new Color(1,0,0), 3f);

        if (hit.collider != null)
        {
            Debug.Log("Raycast hit: " + hit.collider.gameObject.name + ", tag: " + hit.collider.tag);

            if (hit.collider.gameObject.tag == "player")
            {
                anim.SetBool("prompt", true);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    if (!string.IsNullOrEmpty(loadSceneName))
                    {
                        SceneManager.LoadScene(loadSceneName);
                    }
                    else if (toInterior)
                    {
                        SceneTransitionManager.Instance.EnterInterior(doorId, interiorKind, overworldSceneName);
                    }
                    else
                    {
                        SceneTransitionManager.Instance.ExitInterior(doorId, overworldSceneName);
                    }
                }
            }

        }
        else
        {
            anim.SetBool("prompt", false);

        }
    }
}
