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
    // When true, this enemy's own wander/chase state machine is skipped so an
    // external script (e.g. TreeAmbushBehavior) can fully own movement while
    // still reusing onHit/death/bleed/expdrop below.
    [HideInInspector] public bool aiControlledExternally = false;

    // Set right after Instantiate (before Start runs) when restoring a corpse
    // from a chunk reload - see instantiatedecor.RestoreDynamicObjects. Start
    // picks this up and applies the dead state silently, without granting XP
    // or replaying death VFX a second time.
    [HideInInspector] public bool spawnAsDead = false;

    public bool IsDead => isdead;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        baseexpdrop = expdrop;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        temp = sr.color;
        player = GameObject.FindGameObjectWithTag("Player");
        expdrop += player.GetComponent<PlayerMovement>().level * 2;

        if (spawnAsDead)
        {
            ApplyDeadVisualState();
        }
        else
        {
            animator.SetBool("dead", false);
        }
    }

    // Update is called once per frame
    void Update()
    {

        enemyxpscalingtemp();
        if (aiControlledExternally)
        {
            return;
        }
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
        player.GetComponent<PlayerMovement>().exp += expdrop;
        Instantiate(deathEffect, transform.position + new Vector3(0f,0f, -2f), Quaternion.Euler(new Vector3(0f, 180f, 0f)));
        ApplyDeadVisualState();
    }

    // The visual/physical side of being dead - shared by a real kill (death())
    // and silently restoring a corpse recorded before its chunk unloaded.
    void ApplyDeadVisualState()
    {
        isdead = true;
        speed = 0;
        sr.sortingOrder = 2;
        layerorder lo = GetComponent<layerorder>();
        if (lo != null)
        {
            lo.enabled = false;
        }
        animator.SetBool("dead", true);
    }


}
