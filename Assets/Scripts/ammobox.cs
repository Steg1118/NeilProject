using UnityEngine;

public class ammobox : MonoBehaviour
{
    public PlayerMovement pscript;
    bool collected = false;
    public int ammoReplenish;
    public GameObject sfx;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject gunObject = GameObject.FindWithTag("Player");
        pscript = gunObject.GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collected)
        {
            return;
        }

        Debug.Log("COLLIDEDD");
        if (collision.gameObject.CompareTag("Player"))
        {
            collected = true;
            pscript.ammoStored += ammoReplenish;
            Instantiate(sfx);
            Destroy(gameObject);
        }
    }
}
