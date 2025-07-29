using UnityEngine;
using System.Collections;

public class enemybehavior : MonoBehaviour
{
    SpriteRenderer sr;
    public float health;
    public float damageOutput;
    public float speed;
    public Animator animator;
    public GameObject bloodEffect;
    public GameObject deathEffect;
    public GameObject player;
    private Rigidbody2D rb;
    Vector2 direction;
    public float enemywidth;
    public float reactionRange;
    float bleedangle = 0;
    Color temp;
    public bool aggressive;
    bool moving = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        animator.SetBool("dead", false);
        temp = sr.color;
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(transform.position, player.transform.position) < reactionRange)
        {
            movement();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (Time.timeScale == 0f)
            return;

        if (collision.gameObject.CompareTag("Player"))
        {
            player.GetComponent<PlayerMovement>().health = player.GetComponent<PlayerMovement>().health - damageOutput;
        }
    }
    public void onHit(float damage)
    {
        health = health - damage;
        if (health <= 0)
        {
            death();
        }
        StartCoroutine(stall());
        bleed();
       
    }
    void movement()
    {
        if (moving == false)
        {
            moving = true;
            StartCoroutine(movehelper());
        }
    }
    IEnumerator movehelper()
    {
        if (aggressive == false)
        {
            rb.linearVelocity = -direction.normalized * speed;
        }
        else
        {
            rb.linearVelocity = direction.normalized * speed;
        }
        direction = player.transform.position - gameObject.transform.position;
        yield return new WaitForSeconds(.5f);
        moving = false;
    }
    void bleed()
    {
        if ((transform.position.x < (player.transform.position.x + enemywidth)) && (transform.position.x < (player.transform.position.x - enemywidth)))
        {
            bleedangle = 270;
        }
        else if ((transform.position.x > (player.transform.position.x + enemywidth)) && (transform.position.x > (player.transform.position.x - enemywidth)))
        {
            bleedangle = 90;
        }
        else
        {
           
            if (transform.position.y < player.transform.position.y)
            {
                bleedangle = 0;
            }
            else if (transform.position.y > player.transform.position.y)
            {
                bleedangle = 180;
            }
        }
        Instantiate(bloodEffect, transform.position, Quaternion.Euler(transform.rotation.eulerAngles + new Vector3(0, 0, bleedangle)), transform);
    }
    IEnumerator stall()
    {
        sr.color = sr.color + new Color(0.1f, 0f, .0001f);
        yield return new WaitForSeconds(.1f);
        sr.color = temp;
        yield return new WaitForSeconds(.0001f);
        sr.color = sr.color + new Color(1f, 0f, .0001f);
        yield return new WaitForSeconds(.1f);
        sr.color = temp;
    }
    void death()
    {
        
        Instantiate(deathEffect, transform.position + new Vector3(0f,0f, -2f), Quaternion.Euler(new Vector3(0f, 180f, 0f)));
        sr.sortingOrder = 2;
        GetComponent<layerorder>().enabled = false;
        speed = 0;
        animator.SetBool("dead", true);

    }


}
