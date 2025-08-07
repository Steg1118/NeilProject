using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Rendering.Universal;
/*Vector2D inputVector = #########;
float inputMagnitude = Mathf.Min(inputVector.magnitude, 1);
inputVector = inputVector.normalized * inputMagnitude;
skeleton for diagonal speed fix*/

//todo
//reload speed/maybe minigame
//enemy expdrop level scaling, generative world as player moves, add hub world and dialogue
public class PlayerMovement : MonoBehaviour
{
    public float speed;
    public float sprintSpeed;
    public float reloadWalkSpeed;
    [HideInInspector] public float maxSpeed;
    [HideInInspector] public float maxStamina;
    Rigidbody2D rb;
    Animator animator;
    public GameObject hurtSFX;
    public SpriteRenderer sr;
    public Animator UIHeadshotAnim;
    public GameObject cam;
    public GameObject light;
    public GameObject background;
    public GameObject healthmask;
    public GameObject levelUp;
    public GameObject staminamask;
    public GameObject xpmask;
    public GameObject deathscreen;
    public GameObject canvas;
    public GameObject laugh;
    public GameObject gun;
    public GameObject flash;
    public Vector2 direction;
    public float health;
    public float stamina;
    public float staminaRegen;
    public float staminaDrain;
    public float exp;
    public float expToNextLVL;
    public float level;
    public int droprate;
    public float Maxhealth;
    [HideInInspector] public int DetecLevel = 0;
    [HideInInspector] public int PotenLevel = 0;
    [HideInInspector] public int FortLevel = 0;
    [HideInInspector] public int PaceLevel = 0;
    public int TechLevel = 0;
    Color temp;
    public Animator InvAnim;
    public int ammoCount;
    public int ammoStored;
    public int ammoCapacity;
    public float damagedealt;


    public void upSpeed()
    {
        PaceLevel++;
        speed = speed + 0.05f;
        maxSpeed = speed;
        sprintSpeed = sprintSpeed + 0.05f;
    }
    public void switchHeld()
    {
        if(InvAnim.GetInteger("ItemID") == 1)
        {
            InvAnim.SetInteger("ItemID", 2);
            transform.Find("Gun").gameObject.SetActive(false);
            transform.Find("flashlight_0").gameObject.SetActive(true);
        }
        else if(InvAnim.GetInteger("ItemID") == 2)
        {
            InvAnim.SetInteger("ItemID", 1);
            transform.Find("flashlight_0").gameObject.SetActive(false);
            transform.Find("Gun").gameObject.SetActive(true);
        }
    }

    public void upDetec()
    {
        DetecLevel++;
        droprate ++;
        light.GetComponent<Light2D>().pointLightOuterRadius += (0.5f / DetecLevel);
        light.GetComponent<Light2D>().intensity += (0.51f / DetecLevel);
    }
    public void upHp()
    {
        PotenLevel++;
        Maxhealth += 5f;
        health = Maxhealth;
    }
    public void upStamina()
    {
        FortLevel++;
        maxStamina += 5f;
        staminaRegen += 0.01f;
    }
    void Start()
    {
        Maxhealth = health;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        animator.SetBool("dance", false);
        rb.gravityScale = 0;
        maxSpeed = speed;
        maxStamina = stamina;
        temp = sr.color;
    }
    void Update()
    {
        direction = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        animationControl();
        healthcheck();
        xpManager();
        staminaManage();

        if (Input.GetKeyDown(KeyCode.G))
        {
            if (animator.GetBool("dance") == true)
            {
                animator.SetBool("dance", false);
            }
            else
            {
                animator.SetBool("dance", true);
            }
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            switchHeld();
        }
    }

    void FixedUpdate()
    {
        
        rb.linearVelocity = direction * speed;
    }
    public void LevelupFin()
    {
        levelUp.transform.position = new Vector3(levelUp.transform.position.x+10000, levelUp.transform.position.y, levelUp.transform.position.z) ;
        Time.timeScale = 1f;

    }
    void xpManager()
    {
        while(exp >= expToNextLVL)
        {
            level++;
            exp = exp-expToNextLVL;
            expToNextLVL = expToNextLVL * 2;
            levelUp.transform.position = canvas.transform.position;
            Time.timeScale = 0f;
        }
        xpmask.GetComponent<Image>().fillAmount = (float)exp / expToNextLVL;
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (Time.timeScale == 0f)
            return;

        if (collision.gameObject.CompareTag("shootable"))
        {
            health = health - collision.gameObject.GetComponent<enemybehavior>().damageOutput ;
            StartCoroutine(playerDam());
            Instantiate(hurtSFX);
        }
        //if (collision.gameObject.CompareTag("portal1"))
        //{
        //    transform.position = new Vector3(0f, 0f, 0f);
        //    background.GetComponent<AudioSource>().pitch = 0.7f;
        //}

    }
    IEnumerator playerDam()
    {
        yield return new WaitForSeconds(.05f);
        sr.color = new Color(255, 0, 0);
        yield return new WaitForSeconds(.05f);
        sr.color = temp;
        yield return new WaitForSeconds(.05f);
    }
    void staminaManage()
    {
        

        staminamask.GetComponent<Image>().fillAmount = (float)((stamina) / maxStamina);
        if (Input.GetKey(KeyCode.LeftShift))
        {
            if (stamina <= 1)
            {
                speed = maxSpeed;
                return;
            }
            else
            {
                speed = sprintSpeed;
                stamina = stamina - staminaDrain;
            }
        }
        else
        {
            if (stamina >= maxStamina)
            {
                return;
            }
            else
            {
                speed = maxSpeed;
                stamina = stamina + staminaRegen;
            }
        }
    }
        void healthcheck()
    {
        if(health > Maxhealth)
        {
            return;
        }
        healthmask.GetComponent<Image>().fillAmount = (float)((health) / Maxhealth);
      
        
        if (health < (Maxhealth) / 3)
        {
            UIHeadshotAnim.SetInteger("SpriteState", 3);
        }
        else if (health < (2 * Maxhealth) / 3)
        {
            UIHeadshotAnim.SetInteger("SpriteState", 2);
        }
        else
        {
            UIHeadshotAnim.SetInteger("SpriteState", 1);
        }
        if(health <= 0)
        {
            deathscreen.transform.position = canvas.transform.position;
            Instantiate(laugh);
            Time.timeScale = 0;
        }
    }
    void animationControl()
    {
        if (Time.timeScale == 0f) 
            return;
        if ((Input.GetAxis("Horizontal") == 0) && (Input.GetAxis("Vertical") == 0))
        {
            animator.SetBool("Moving", false);
        }
        else
        {
            animator.SetBool("Moving", true);
        }
        animator.SetFloat("MoveX", Input.GetAxis("Horizontal"));
        animator.SetFloat("MoveY", Input.GetAxis("Vertical"));

    }

}