using UnityEngine;
using System.Collections;
public class GunMovement : MonoBehaviour
{
    public GameObject player;
    public GameObject click;
    public GameObject reloadeffect;
    public Vector3 direction;
    public Vector3 defaultt;
    public Animator animator;
    public float shotDistance;
    public LayerMask hitLayers;
    public AudioSource gunAudio;
    public AudioClip gunshotClip;
    public float vshakelevel;
    public float hshakelevel;
    public GameObject cam;
    public float shakeduration;
    public GameObject sparkPrefab;
    public float gunDistance;
    public float storedState;
    PlayerMovement playerscript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Start()
    {
        animator = GetComponent<Animator>();
        gunAudio = GetComponent<AudioSource>();
        defaultt = new Vector3(gunDistance,0,0);
        playerscript = player.GetComponent<PlayerMovement>();
    }

    public void upGunCap()
    {
        playerscript.TechLevel++;
        playerscript.ammoCapacity++;
        playerscript.damagedealt += 0.25f;
    }
    // Update is called once per frame
    void Update()
    {
       
    
        direction = new Vector3(normalh(), normalv(), 0f);

        animStore();
        GunDirection();


        if (Input.GetKeyDown(KeyCode.R))
        {
            Reload();
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }
    void animStore()
    {
        if ((defaultt.x == gunDistance) && (defaultt.y == 0))//right == 1
        {
            animator.SetFloat("GunState", 1);
        }
        if ((defaultt.x == -gunDistance) && (defaultt.y == 0))//left == 2
        {
            animator.SetFloat("GunState", 2);
        }
        if ((defaultt.x == 0) && (defaultt.y == -gunDistance))//down ==3
        {
            animator.SetFloat("GunState", 3);
        }
        if ((defaultt.x == 0) && (defaultt.y == gunDistance))//up == 4
        {
            animator.SetFloat("GunState", 4);
        }
    }
    void GunDirection()
    {
        if (Time.timeScale == 0f)
            return;
        if ((direction.x == gunDistance) && (direction.y == 0))//right == 1
        {
            animator.SetFloat("GunState", 1);
        }
        if ((direction.x == -gunDistance) && (direction.y == 0))//left == 2
        {
            animator.SetFloat("GunState", 2);
        }
        if ((direction.x == 0) && (direction.y == -gunDistance))//down ==3
        {
            animator.SetFloat("GunState", 3);
        }
        if ((direction.x == 0) && (direction.y == gunDistance))//up == 4
        {
            animator.SetFloat("GunState", 4);
        }



        if (!(((direction.x == gunDistance) && (direction.y == gunDistance)) || ((direction.x == -gunDistance) && (direction.y == -gunDistance)) || ((direction.x == gunDistance) && (direction.y == -gunDistance)) || ((direction.x == -gunDistance) && (direction.y == gunDistance))))
        {
            if (!((direction.x == 0) && (direction.y == 0)))
            {
                defaultt = direction;
            }
        }
        transform.position = player.transform.position + defaultt;
    }
    void Reload()
    {
        if (playerscript.ammoStored == 0)
        {
            return;
        }
        if (Time.timeScale == 0f)
            return;

        StartCoroutine(ReloadHelper());
        Instantiate(reloadeffect);
    }
    IEnumerator ReloadHelper()
    {
        if (player.GetComponent<PlayerMovement>().staminaRegen != 0)
        {
            float temp = player.GetComponent<PlayerMovement>().speed;
            float temp2 = player.GetComponent<PlayerMovement>().sprintSpeed;
            float temp3 = player.GetComponent<PlayerMovement>().staminaRegen;
            player.GetComponent<PlayerMovement>().speed = player.GetComponent<PlayerMovement>().reloadWalkSpeed;
            player.GetComponent<PlayerMovement>().sprintSpeed = player.GetComponent<PlayerMovement>().reloadWalkSpeed + 0.5f;
            player.GetComponent<PlayerMovement>().staminaRegen = 0;
            yield return new WaitForSeconds(1f);
            player.GetComponent<PlayerMovement>().speed = temp;
            player.GetComponent<PlayerMovement>().sprintSpeed = temp2;
            player.GetComponent<PlayerMovement>().staminaRegen = temp3;
        }

        if (playerscript.ammoCapacity <= playerscript.ammoStored)
        {
            playerscript.ammoStored = playerscript.ammoStored - (playerscript.ammoCapacity - playerscript.ammoCount);
            playerscript.ammoCount = playerscript.ammoCapacity;
        }
        else
        {
            if ((playerscript.ammoCount + playerscript.ammoStored) < playerscript.ammoCapacity)//ifthe relaod is gonna be smaller than capacity
            {
                playerscript.ammoCount = playerscript.ammoCount + playerscript.ammoStored;
                playerscript.ammoStored = 0;
            }
            else
            {
                playerscript.ammoStored = playerscript.ammoStored - (playerscript.ammoCapacity - playerscript.ammoCount);
                playerscript.ammoCount = playerscript.ammoCapacity;
            }
        }
    }

    void Shoot()
    {
        if (playerscript.ammoCount == 0)
        {
            Instantiate(click);
            return;
        }
        if (Time.timeScale == 0f) 
            return;

        gunAudio.PlayOneShot(gunshotClip);
        camshake();
        sparkParticle();
        playerscript.ammoCount--;

        Vector2 origin = transform.position;
        Vector2 directionshot = new Vector2(0f,0f);
        if ((defaultt.x == gunDistance) && (defaultt.y == 0))//left
        {
            directionshot = -transform.right;
        }
        if ((defaultt.x == -gunDistance) && (defaultt.y == 0))//right
        {
            directionshot = transform.right;
        }
        if ((defaultt.x == 0) && (defaultt.y == -gunDistance))//down
        {
            directionshot = -transform.up;
        }
        if ((defaultt.x == 0) && (defaultt.y == gunDistance))//up 
        {
            directionshot = transform.up;
        }
        

        RaycastHit2D hit = Physics2D.Raycast(origin, directionshot, shotDistance, hitLayers);

        Debug.DrawRay(origin, directionshot * shotDistance, Color.red, 0.5f);

        if (hit.collider != null)
        {
            Debug.Log("Hit: " + hit.collider.gameObject.name);
            if (hit.collider.gameObject.layer == LayerMask.NameToLayer("reactable"))
            {
                Vector3 pos = hit.collider.gameObject.transform.position;
                pos.y = transform.position.y;
                if ((transform.position.x < (hit.collider.gameObject.transform.position.x + 1.5)) && (transform.position.x < (hit.collider.gameObject.transform.position.x - 1.5)))
                {
                    pos = pos + new Vector3(-0.5f,0f,0f);
                }
                else if((transform.position.x > (hit.collider.gameObject.transform.position.x + 1.5)) && (transform.position.x > (hit.collider.gameObject.transform.position.x - 1.5)))
                {
                    pos = pos + new Vector3(0.5f, 0f, 0f);
                }
                else
                {
                    pos = hit.collider.gameObject.transform.position;
                    pos.x = transform.position.x;
                    if (transform.position.y < hit.collider.gameObject.transform.position.y)
                    {
                        pos = pos + new Vector3(0f, -0.5f, 0f);
                    }
                    else if (transform.position.y > hit.collider.gameObject.transform.position.y)
                    {
                        pos = pos + new Vector3(0f, 0.5f, 0f);
                    }
                }
                Instantiate(sparkPrefab, pos, Quaternion.Euler(transform.rotation.eulerAngles + new Vector3(0, 0, 180)));
            }
            else if (hit.collider.gameObject.layer == LayerMask.NameToLayer("shootable"))
            {
                enemybehavior enemyscript = hit.collider.GetComponent<enemybehavior>();
                if (enemyscript != null)
                {
                    enemyscript.onHit(playerscript.damagedealt);
                }
            }
        }
        else
        {
            Debug.Log("Missed");
        }

    }

    void sparkParticle()
    {
        if ((defaultt.x == gunDistance) && (defaultt.y == 0))//right
        {
            Instantiate(sparkPrefab, transform.position + new Vector3(0.5f, 0f, 0f), transform.rotation);
        }
        if ((defaultt.x == -gunDistance) && (defaultt.y == 0))//left 
        {
            Instantiate(sparkPrefab, transform.position + new Vector3(-0.5f, 0f, 0f), transform.rotation);
        }
        if ((defaultt.x == 0) && (defaultt.y == -gunDistance))//down 
        {
            Instantiate(sparkPrefab, transform.position + new Vector3(0f, -0.5f, 0f), transform.rotation);
        }
        if ((defaultt.x == 0) && (defaultt.y == gunDistance))//up 
        {
            Instantiate(sparkPrefab, transform.position + new Vector3(0f, 0.5f, 0f), transform.rotation);
        }
    }


    void camshake()
    {
        if (Time.timeScale == 0f) return;
        StartCoroutine(Shake());
    }

    IEnumerator Shake()
    {
        
        cam.transform.position = cam.transform.position + new Vector3(hshakelevel, vshakelevel, 0f);
        yield return new WaitForSeconds(shakeduration);
        cam.transform.position = cam.transform.position + new Vector3(-hshakelevel, -vshakelevel, 0f);
        yield return new WaitForSeconds(shakeduration);
        cam.transform.position = cam.transform.position + new Vector3(hshakelevel, vshakelevel, 0f);
        yield return new WaitForSeconds(shakeduration);
        cam.transform.position = cam.transform.position + new Vector3(-hshakelevel, -vshakelevel, 0f);
        yield return new WaitForSeconds(shakeduration);
        cam.transform.position = player.transform.position + new Vector3(0f, 0f, -22f);
    }



    float normalh()
    {
        if (Input.GetAxis("Horizontalalt") > 0)
        {
            return gunDistance;
        }
        else if (Input.GetAxis("Horizontalalt") < 0)
        {
            return -gunDistance;
        }
        else
        {
            return 0;
        }
    }
    float normalv()
    {
        if (Input.GetAxis("Verticalalt") > 0)
        {
            return gunDistance;
        }
        else if (Input.GetAxis("Verticalalt") < 0)
        {
            return -gunDistance;
        }
        else
        {
            return 0;
        }
    }
}
