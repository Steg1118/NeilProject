using UnityEngine;

public class backgroundextender : MonoBehaviour
{
    public GameObject player;
    SpriteRenderer sr;
    BoxCollider bc;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        sr = GetComponent<SpriteRenderer>();
        bc = GetComponent<BoxCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        if((Mathf.Abs(player.transform.position.y) >= Mathf.Abs(sr.size.y/2-20)) || (Mathf.Abs(player.transform.position.x) >= Mathf.Abs(sr.size.x/2 - 20)))
        {
            sr.size = new Vector2(sr.size.x * 2, sr.size.y * 2);
            bc.size = new Vector2(sr.size.x, sr.size.y);
        }
    }
}
