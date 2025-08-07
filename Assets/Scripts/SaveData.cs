using UnityEngine;

public class SaveData
{
    Vector3 PlayerPos;
    float exp;
    float expToNextLVL;
    int PlayerHeldItemValue;
    float level;
    int droprate;
    float Maxhealth;
    int DetecLevel;
    int PotenLevel;
    int FortLevel;
    int PaceLevel;
    int TechLevel;
    int ammoCount;
    int ammoStored;
    int ammoCapacity;
    float damagedealt;
    float speed;
    float sprintSpeed;
    float reloadWalkSpeed;
    float maxSpeed;
    float maxStamina;

    public SaveData()
    {

    }
    public void FillData(PlayerMovement player)
    {
        PlayerPos = player.transform.position;
        this.exp = player.exp;
        this.expToNextLVL = player.expToNextLVL;
        PlayerHeldItemValue = player.InvAnim.GetInteger("ItemID");
        this.level = player.level;
        this.droprate = player.droprate;
        this.Maxhealth = player.Maxhealth;
        this.DetecLevel = player.DetecLevel;
        this.PotenLevel = player.PotenLevel;
        this.FortLevel = player.FortLevel;
        this.PaceLevel = player.PaceLevel;
        this.TechLevel = player.TechLevel;
        this.ammoCount = player.ammoCount;
        this.ammoStored = player.ammoStored;
        this.ammoCapacity = player.ammoCapacity;
        this.damagedealt = player.damagedealt;
        this.speed = player.speed;
        this.sprintSpeed = player.sprintSpeed;
        this.reloadWalkSpeed = player.reloadWalkSpeed;
        this.maxSpeed = player.maxSpeed;
        this.maxStamina = player.maxStamina;
    }
    public void ReturnData(PlayerMovement player)
    {
        player.transform.position = PlayerPos;
        player.exp = this.exp;
        player.expToNextLVL = this.expToNextLVL;
        player.InvAnim.SetInteger("ItemID", PlayerHeldItemValue);
        player.level = this.level;
        player.droprate = this.droprate;
        player.Maxhealth = this.Maxhealth;
        player.DetecLevel = this.DetecLevel;
        player.PotenLevel = this.PotenLevel;
        player.FortLevel = this.FortLevel;
        player.PaceLevel = this.PaceLevel;
        player.TechLevel = this.TechLevel;
        player.ammoCount =this.ammoCount;
        player.ammoStored = this.ammoStored;
        player.ammoCapacity = this.ammoCapacity;
        player.damagedealt = this.damagedealt;
        player.speed = this.speed;
        player.sprintSpeed = this.sprintSpeed;
        player.reloadWalkSpeed = this.reloadWalkSpeed;
        player.maxSpeed = this.maxSpeed;
        player.maxStamina = this.maxStamina;
    }
}
