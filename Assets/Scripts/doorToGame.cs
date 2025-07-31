using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif
public class doorToGame : MonoBehaviour
{
    public float shotDistance;
    public LayerMask hitLayers;
    public Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x,transform.position.y), Vector2.up, shotDistance, hitLayers);

        Debug.DrawRay(new Vector2(transform.position.x, transform.position.y), Vector2.up, new Color(1,0,0), 3f);

        if (hit.collider != null)
        {
            Debug.Log("Raycast hit: " + hit.collider.gameObject.name + ", tag: " + hit.collider.tag);
        
            if (hit.collider.gameObject.tag == "player")
            {
                anim.SetBool("prompt", true);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    SceneManager.LoadScene("Game");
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
