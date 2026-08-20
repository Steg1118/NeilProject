using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    PlayerMovement player;
    Color temp;
    public SpriteRenderer sr;
    public GameObject hurtSFX;
    public Animator UIHeadshotAnim;
    public GameObject healthmask;
    public GameObject deathscreen;
    public GameObject canvas;
    public GameObject laugh;

    void Start()
    {
        player = GetComponent<PlayerMovement>();
        temp = sr.color;
    }

    void Update()
    {
        healthcheck();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (Time.timeScale == 0f)
            return;

        if (collision.gameObject.CompareTag("shootable"))
        {
            player.health = player.health - collision.gameObject.GetComponent<enemybehavior>().damageOutput;
            StartCoroutine(playerDam());
            Instantiate(hurtSFX);
        }
    }
    IEnumerator playerDam()
    {
        yield return new WaitForSeconds(.05f);
        sr.color = new Color(255, 0, 0);
        yield return new WaitForSeconds(.05f);
        sr.color = temp;
        yield return new WaitForSeconds(.05f);
    }
    void healthcheck()
    {
        if (player.health > player.Maxhealth)
        {
            return;
        }
        healthmask.GetComponent<Image>().fillAmount = (float)(player.health / player.Maxhealth);

        if (player.health < player.Maxhealth / 3)
        {
            UIHeadshotAnim.SetInteger("SpriteState", 3);
        }
        else if (player.health < (2 * player.Maxhealth) / 3)
        {
            UIHeadshotAnim.SetInteger("SpriteState", 2);
        }
        else
        {
            UIHeadshotAnim.SetInteger("SpriteState", 1);
        }
        if (player.health <= 0)
        {
            deathscreen.transform.position = canvas.transform.position;
            Instantiate(laugh);
            Time.timeScale = 0;
        }
    }
}
