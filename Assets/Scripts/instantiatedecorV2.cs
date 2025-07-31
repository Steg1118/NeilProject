using UnityEngine;
using System.Collections;
using System.Collections.Generic; 
public class instantiatedecorV2 : MonoBehaviour
{
    public float spawnRadius;
    public float spawnOverlapRadius;
    public List<GameObject> decors = new List<GameObject>();

    void Start()
    {
        for (int i = 0; i < decors.Count; i++)
        {
            spawndecor(decors[i]);
        }
    }
    void spawndecor(GameObject decor) 
    {
        for(float i= 0;i < spawnRadius*2; i+= spawnOverlapRadius/spawnRadius)
        {
            for(float j=0;j < spawnRadius*2; j+= spawnOverlapRadius / spawnRadius)
            {

                int populateChoice = Random.Range(0, 2);
                transform.position = new Vector3(i + Random.Range(-spawnRadius, spawnRadius), j + Random.Range(-spawnRadius, spawnRadius), 0);
                Instantiate(decor, transform);
                
            }
        }
    }

 
}
