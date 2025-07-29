using UnityEngine;
using System.Collections;
using System.Collections.Generic; 
public class instantiatedecor : MonoBehaviour
{
    public float spawnRadius;
    public float spawnOverlapRadius;
    public int spawnCount;
    public List<GameObject> decors = new List<GameObject>();
    Vector2[] filled;
    bool isSpaced;
    int filledCount = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        filled = new Vector2[spawnCount * decors.Count];
        for (int i = 0; i < decors.Count; i++)
        {
            spawndecor(decors[i]);
        }
    }
    void spawndecor(GameObject decor) 
    {
        for (int i = 0; i < spawnCount; i++)
        {
            isSpaced = true;
            Vector2 randomPos = Random.insideUnitCircle * spawnRadius;
            for (int j = 0; j < filledCount; j++)
            {
                if ( ((randomPos.x + spawnOverlapRadius > filled[j].x)&&(randomPos.x - spawnOverlapRadius < filled[j].x)) && ((randomPos.y + spawnOverlapRadius > filled[j].y) && (randomPos.y - spawnOverlapRadius < filled[j].y)) )
                {
                    i--;
                    isSpaced = false;
                }
            }
            if (isSpaced == true)
            {
                Instantiate(decor, randomPos, decor.transform.rotation);
                filled[filledCount] = randomPos;
                filledCount++;
            }

        }
    }

 
}
