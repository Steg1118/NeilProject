using UnityEngine;

public class layerorder : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject player;
    public SpriteRenderer sr;
    public int lowerlevel;
    public int upperlevel;
    public float layeroffset;
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y - layeroffset > player.transform.position.y)
        {
            sr.sortingOrder = lowerlevel;
        }
        else
        {
            sr.sortingOrder = upperlevel;
        }
    }
}
