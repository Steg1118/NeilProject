using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic; 
#if UNITY_EDITOR
using UnityEditor;
#endif
public class doorToScript : MonoBehaviour
{
    GameObject saveManager;
    public float shotDistance;
    public LayerMask hitLayers;
    public bool DetectNorth;
    private int dir = 1;
    public Animator anim;
    public Seeds seed;
    public int interiorSeed;
    private string interiorScene;
    public bool toInterior;
    public bool setSeed;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [System.Serializable]
    public class Seeds
    {
        [SerializeField] public List<string> RandomScenes = new List<string>();
        [SerializeField] public List<string> Scenes = new List<string>();
        public Seeds(List<string> RS, List<string> S)
        {
            RandomScenes = RS;
            Scenes = S;
        }
         public List<string> GetRandomScenes()
        {
            return RandomScenes;
        }
        public List<string> GetScenes()
        {
            return Scenes;
        }
    }
    void Start()
    {
        saveManager = GameObject.FindGameObjectsWithTag("saveManager")[0];
        saveManager.GetComponent<SaveLoadManager>().saveGame();
        anim = gameObject.GetComponent<Animator>();
        if (setSeed == false)
        {
            interiorScene = seed.GetRandomScenes()[Random.Range(0, seed.GetRandomScenes().Count)];
        }
        else
        {
            interiorScene = seed.GetScenes()[interiorSeed];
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
                    StartCoroutine(Save());
                    
                    SceneManager.LoadScene(interiorScene);
                    Time.timeScale = 1;
                }
            }
         
        }
        else
        {
            anim.SetBool("prompt", false);

        }
    }
    IEnumerator Save()
    {
        saveManager.GetComponent<SaveLoadManager>().saveGame();
        
        if(toInterior)
        {
            saveManager.GetComponent<ChunkSaveLoadManager>().SaveWorld();
            saveManager.GetComponent<SaveLoadManager>().savePos();
        }
        yield return null;
    }
}
