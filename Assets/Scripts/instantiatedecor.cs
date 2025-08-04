using UnityEngine;
using System.Collections;
using System.Collections.Generic; 
public class instantiatedecor : MonoBehaviour
{
    public float spawnRadius;
    public List<int> decorsSpawnCount = new List<int>();
    public List<float> spawnOverlapRadius = new List<float>();
    public List<Vector3> usedTiles = new List<Vector3>();
    public List<GameObject> decors = new List<GameObject>();
    public GameObject player;
    public LayerMask hitlayers;
    bool isSpaced;
    Vector3 currPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currPos = new Vector3(0,0,0);
        usedTiles.Add(currPos);
        transform.position = currPos;
        player = GameObject.FindGameObjectWithTag("Player");
        spawn();
        if(spawnRadius < 30)
        {
            spawnRadius = 30;
        }
    }
    void Update()
    {
        renderTrees();
    }
    void renderTrees()
    {
        if (Vector3.Distance(currPos, player.transform.position) > (spawnRadius-20))
        {
            if (Mathf.Abs(player.transform.position.y - currPos.y) > Mathf.Abs(player.transform.position.x - currPos.x))
            {
                if (player.transform.position.y > currPos.y)
                {
                    currPos += new Vector3(0, spawnRadius * 2, 0);

                    
                    if (!usedTiles.Contains(currPos))
                    {
                        spawn();
                        usedTiles.Add(currPos);
                    }
                    
                    
                }
                else
                {
                    currPos += new Vector3(0, -spawnRadius * 2, 0);
                    
                    
                    if (!usedTiles.Contains(currPos))
                    {
                        spawn();
                        usedTiles.Add(currPos);
                    }
                    
                    
                }
            }
            else
            {
                if (player.transform.position.x > currPos.x)
                {
                    currPos += new Vector3(spawnRadius * 2, 0, 0);
                    
                        
                    if (!usedTiles.Contains(currPos))
                    {
                        spawn();
                        usedTiles.Add(currPos);
                    }
                    
                    
                }
                else
                {
                    currPos += new Vector3(-spawnRadius * 2, 0, 0);
 
                   
                    if (!usedTiles.Contains(currPos))
                    {
                        spawn();
                        usedTiles.Add(currPos);
                    }
                    
                   
                }
            }
            
        }
    }
    public void spawn()
    {
        for (int i = 0; i < decors.Count; i++)
        {
            spawndecor(decors[i], decorsSpawnCount[i], spawnOverlapRadius[i]);
        }
    }
    void spawndecor(GameObject decor, int spawnCount, float spawnOverlapRadius) 
    {
        
        for (int i = 0; i < spawnCount; i++)
        {
            isSpaced = true;
            Vector2 randomPos = new Vector2(currPos.x, currPos.y) + new Vector2(Random.Range(-spawnRadius, spawnRadius), Random.Range(-spawnRadius, spawnRadius));

            transform.position = new Vector3(randomPos.x, randomPos.y, 0);
            Collider2D overlap = Physics2D.OverlapCircle(transform.position, spawnOverlapRadius, hitlayers);
  

            if ((overlap != null))
            {

                isSpaced = false;
            }
            
            if (isSpaced == true)
            {
                Instantiate(decor, randomPos, decor.transform.rotation);
            }

        }
            
    }

 
}
