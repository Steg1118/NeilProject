using UnityEngine;
using UnityEngine.UI;
/*Vector2D inputVector = #########;
float inputMagnitude = Mathf.Min(inputVector.magnitude, 1);
inputVector = inputVector.normalized * inputMagnitude;
skeleton for diagonal speed fix*/
public class PlayerMovement : MonoBehaviour
{
    public float speed;
    public float sprintSpeed;
   
    float maxSpeed;
    float maxStamina;
    Rigidbody2D rb;
    Animator animator;
    public Animator UIHeadshotAnim;
    public GameObject healthmask;
    public GameObject staminamask;
    public GameObject xpmask;
    public GameObject deathscreen;
    public GameObject canvas;
    public GameObject laugh;
    public Vector2 direction;
    public float health;
    public float stamina;
    public float staminaRegen;
    public float staminaDrain;
    public float exp;
    public float expToNextLVL;
    public float level;
    float Maxhealth;

    void Start()
    {
        Maxhealth = health;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        animator.SetBool("dance", false);
        rb.gravityScale = 0;
        maxSpeed = speed;
        maxStamina = stamina;
    }
    void Update()
    {
        direction = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        animationControl();
        healthcheck();
        xpManager();
        staminaManage();

        if (Input.GetKeyDown(KeyCode.F))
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
    }

    void FixedUpdate()
    {
        
        rb.linearVelocity = direction * speed;
    }
    void xpManager()
    {
        while(exp >= expToNextLVL)
        {
            level++;
            exp = exp-expToNextLVL;
            expToNextLVL = expToNextLVL * 2;
            
        }
        xpmask.GetComponent<Image>().fillAmount = (float)exp / expToNextLVL;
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
            if (stamina >= 50)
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