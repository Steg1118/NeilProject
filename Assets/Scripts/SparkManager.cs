using UnityEngine;
using System.Collections;
public class SparkManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        StartCoroutine(destroyParticle());
    }
    IEnumerator destroyParticle()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
