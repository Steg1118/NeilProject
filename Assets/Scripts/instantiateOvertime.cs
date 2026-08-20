using UnityEngine;
using System.Collections;
using System.Collections.Generic; 
public class instantiateOvertime : MonoBehaviour
{
    public float spawnRadius;
    public int spawnCount;
    public bool usingplayerstats;
    public GameObject player;
    public float timeBetweenSpawns;
    public List<GameObject> decors = new List<GameObject>();

    instantiatedecor chunkStreamer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        chunkStreamer = GetComponent<instantiatedecor>();
        for (int i = 0; i < decors.Count; i++)
        {
            StartCoroutine(spawndecor(decors[i]));
        }
        player = GameObject.FindGameObjectWithTag("Player");
    }
    private void Update()
    {
        if (usingplayerstats)
        {
            spawnCount = player.GetComponent<PlayerMovement>().droprate;
        }
    }
    IEnumerator spawndecor(GameObject decor)
    {
        while (true)
        { 
            for (int i = 0; i < spawnCount; i++)
            {
                Vector2 randomPos = new Vector2 (player.transform.position.x,player.transform.position.y) + Random.insideUnitCircle * spawnRadius;
                GameObject spawned = Instantiate(decor, randomPos, decor.transform.rotation);
                if (chunkStreamer != null)
                {
                    chunkStreamer.RegisterDynamicObject(spawned, decor.name);
                }
            }

            yield return new WaitForSeconds(timeBetweenSpawns);
        }
     
    }

}
