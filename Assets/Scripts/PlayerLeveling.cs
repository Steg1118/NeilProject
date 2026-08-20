using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;

public class PlayerLeveling : MonoBehaviour
{
    PlayerMovement player;
    public GameObject light;
    public GameObject levelUp;
    public GameObject xpmask;
    public GameObject canvas;

    void Start()
    {
        player = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        xpManager();
    }

    void xpManager()
    {
        while (player.exp >= player.expToNextLVL)
        {
            player.level++;
            player.exp = player.exp - player.expToNextLVL;
            player.expToNextLVL = player.expToNextLVL * 2;
            levelUp.transform.position = canvas.transform.position;
            Time.timeScale = 0f;
        }
        xpmask.GetComponent<Image>().fillAmount = (float)player.exp / player.expToNextLVL;
    }

    public void LevelupFin()
    {
        levelUp.transform.position = new Vector3(levelUp.transform.position.x + 10000, levelUp.transform.position.y, levelUp.transform.position.z);
        Time.timeScale = 1f;
    }

    public void upSpeed()
    {
        player.PaceLevel++;
        player.baseSpeed += 0.05f;
        player.sprintSpeed += 0.05f;
    }
    public void upDetec()
    {
        player.DetecLevel++;
        player.droprate++;
        light.GetComponent<Light2D>().pointLightOuterRadius += (0.5f / player.DetecLevel);
        light.GetComponent<Light2D>().intensity += (0.51f / player.DetecLevel);
    }
    public void upHp()
    {
        player.PotenLevel++;
        player.Maxhealth += 5f;
        player.health = player.Maxhealth;
    }
    public void upStamina()
    {
        player.FortLevel++;
        player.maxStamina += 5f;
        player.staminaRegen += 0.01f;
    }
}
