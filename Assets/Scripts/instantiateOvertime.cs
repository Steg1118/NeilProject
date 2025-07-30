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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (usingplayerstats)
        {
            spawnCount = 1;
        }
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
                Vector2 randomPos = Random.insideUnitCircle * spawnRadius;
                Instantiate(decor, randomPos, decor.transform.rotation);
            }

            yield return new WaitForSeconds(timeBetweenSpawns);
        }
     
    }

}
