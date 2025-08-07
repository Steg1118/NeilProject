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
    public string scene;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = gameObject.GetComponent<Animator>();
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
                    SceneManager.LoadScene(scene);
                    Time.timeScale = 1;
                }
            }
         
        }
        else
        {
            anim.SetBool("prompt", false);

        }
    }

}
