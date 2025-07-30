using UnityEngine;
using System.Collections;

public class enemybehavior : MonoBehaviour
{
    SpriteRenderer sr;
    public float health;
    public float damageOutput;
    public float speed;
    public float wanderspeed;
    public Animator animator;
    public GameObject bloodEffect;
    public GameObject deathEffect;
    public GameObject player;
    private Rigidbody2D rb;
    public float timeagroloops;
    Vector2 direction;
    public float enemywidth;
    public float reactionRange;
    float bleedangle = 0;
    Color temp;
    public float expdrop;
    float baseexpdrop;
    public bool aggressive;
    bool moving = false;
    bool isdead = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        baseexpdrop = expdrop;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        animator.SetBool("dead", false);
        temp = sr.color;
        player = GameObject.FindGameObjectWithTag("Player");
        expdrop += player.GetComponent<PlayerMovement>().level * 2;
    }

    // Update is called once per frame
    void Update()
    {

        enemyxpscalingtemp();
        if (Vector2.Distance(transform.position, player.transform.position) < reactionRange)
        {
            movement();
        }
        else
        {
            if (isdead == false)
            {
                if (moving == false)
                {
                    moving = true;
                    StartCoroutine(wander());
                }
            }
        }
    }
    public void enemyxpscalingtemp()
    {
        expdrop = baseexpdrop + (player.GetComponent<PlayerMovement>().level * 2);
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
    IEnumerator wander()
    {

        rb.linearVelocity = direction.normalized * wanderspeed;
        direction = new Vector3(Random.Range(-180, 180), Random.Range(-180, 180), transform.position.z);
        yield return new WaitForSeconds(1.2f);
        moving = false;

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
        float timeElapsed = 0;
        while(timeElapsed < timeagroloops)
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
            timeElapsed+=0.5f;
        }
       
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
        isdead = true;
        player.GetComponent<PlayerMovement>().exp += expdrop;
        Instantiate(deathEffect, transform.position + new Vector3(0f,0f, -2f), Quaternion.Euler(new Vector3(0f, 180f, 0f)));
        sr.sortingOrder = 2;
        GetComponent<layerorder>().enabled = false;
        speed = 0;
        animator.SetBool("dead", true);

    }


}
