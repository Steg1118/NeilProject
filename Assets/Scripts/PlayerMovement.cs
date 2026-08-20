using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;
using System.Collections;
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
    [FormerlySerializedAs("maxSpeed")] public float baseSpeed;
    public float maxStamina;
    Rigidbody2D rb;
    Animator animator;
    public GameObject cam;
    public GameObject background;
    public GameObject staminamask;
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
    public InventoryManager inventoryManager;
    public int ammoCount;
    public int ammoStored;
    public int ammoCapacity;
    public float damagedealt;
    bool isReloading;

    // Called by GunMovement while reloading: forces walk-speed movement for the
    // duration, using real (unscaled) time so a pause mid-reload can't strand it.
    public void TriggerReloadSlow(float duration)
    {
        if (isReloading)
            return;
        StartCoroutine(ReloadSlowRoutine(duration));
    }
    IEnumerator ReloadSlowRoutine(float duration)
    {
        isReloading = true;
        yield return new WaitForSecondsRealtime(duration);
        isReloading = false;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        animator.SetBool("dance", false);
        rb.gravityScale = 0;
    }
    void Update()
    {
        direction = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        animationControl();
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
            inventoryManager.HotkeySwap();
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = direction * speed;
    }
    void staminaManage()
    {
        if (Time.timeScale == 0f)
            return;

        staminamask.GetComponent<Image>().fillAmount = (float)(stamina / maxStamina);

        if (isReloading)
        {
            speed = reloadWalkSpeed;
        }
        else if (Input.GetKey(KeyCode.LeftShift) && stamina > 0f)
        {
            speed = sprintSpeed;
            stamina = Mathf.Max(0f, stamina - staminaDrain);
        }
        else
        {
            speed = baseSpeed;
            if (stamina < maxStamina)
            {
                stamina = Mathf.Min(maxStamina, stamina + staminaRegen);
            }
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
