using UnityEngine;

public class ammobox : MonoBehaviour
{
    public GunMovement gunscript;
    bool collected = false;
    public int ammoReplenish;
    public GameObject sfx;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject gunObject = GameObject.FindWithTag("Gun");
        gunscript = gunObject.GetComponent<GunMovement>();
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
            gunscript.ammoStored += ammoReplenish;
            Instantiate(sfx);
            Destroy(gameObject);
        }
    }
}
