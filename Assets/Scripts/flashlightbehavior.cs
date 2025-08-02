using UnityEngine;
using System.Collections;
public class flashlightbehavior : MonoBehaviour
{
    public GameObject player;
    public GameObject light;
    public Vector3 direction;
    public Vector3 defaultt;
    public Animator animator;
    public float flashDistance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.SetInteger("FlashState", 1);
        defaultt = player.transform.position + new Vector3(flashDistance, 0f, 0f);
        Debug.Log("Start defaultt offset: " + defaultt);
    }

    // Update is called once per frame
    void Update()
    {


        direction = new Vector3(normalh(), normalv(), 0f);


        FlashDirection();



    }
    void FlashDirection()
    {
        if (Time.timeScale == 0f)
            return;
        if ((direction.x == flashDistance) && (direction.y == 0))//right == 1
        {
            animator.SetInteger("FlashState", 1);
            light.transform.position = new Vector3 (transform.position.x + flashDistance, transform.position.y, transform.position.z);
            light.transform.rotation = Quaternion.Euler(new Vector3(0, 90, 0));
        }
        if ((direction.x == -flashDistance) && (direction.y == 0))//left == 2
        {
            animator.SetInteger("FlashState", 2);
            light.transform.position = new Vector3(transform.position.x - flashDistance, transform.position.y, transform.position.z);
            light.transform.rotation = Quaternion.Euler(new Vector3(0, -90, 0));
        }
        if ((direction.x == 0) && (direction.y == -flashDistance))//down ==3
        {
            animator.SetInteger("FlashState", 3);
            light.transform.position = new Vector3(transform.position.x, transform.position.y - flashDistance, transform.position.z);
            light.transform.rotation = Quaternion.Euler(new Vector3(0, 0, -90));
        }
        if ((direction.x == 0) && (direction.y == flashDistance))//up == 4
        {
            animator.SetInteger("FlashState", 4);
            light.transform.position = new Vector3(transform.position.x, transform.position.y + flashDistance, transform.position.z);
            light.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 90));
        }



        if (!(((direction.x == flashDistance) && (direction.y == flashDistance)) || ((direction.x == -flashDistance) && (direction.y == -flashDistance)) || ((direction.x == flashDistance) && (direction.y == -flashDistance)) || ((direction.x == -flashDistance) && (direction.y == flashDistance))))
        {
            if (!((direction.x == 0) && (direction.y == 0)))
            {
                defaultt = direction;
            }
        }
        transform.position = player.transform.position + defaultt;
    }
 

    float normalh()
    {
        if (Input.GetAxis("Horizontalalt") > 0)
        {
            return flashDistance;
        }
        else if (Input.GetAxis("Horizontalalt") < 0)
        {
            return -flashDistance;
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
            return flashDistance;
        }
        else if (Input.GetAxis("Verticalalt") < 0)
        {
            return -flashDistance;
        }
        else
        {
            return 0;
        }
    }
}
