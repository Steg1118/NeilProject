using UnityEngine;

public class SaveData
{
    [SerializeField] private float exp;
    [SerializeField] private float expToNextLVL;
    [SerializeField] private int PlayerHeldItemValue;
    [SerializeField] private float level;
    [SerializeField] private int droprate;
    [SerializeField] private float Maxhealth;
    [SerializeField] private int DetecLevel;
    [SerializeField] private int PotenLevel;
    [SerializeField] private int FortLevel;
    [SerializeField] private int PaceLevel;
    [SerializeField] private int TechLevel;
    [SerializeField] private int ammoCount;
    [SerializeField] private int ammoStored;
    [SerializeField] private int ammoCapacity;
    [SerializeField] private float damagedealt;
    [SerializeField] private float speed;
    [SerializeField] private float sprintSpeed;
    [SerializeField] private float reloadWalkSpeed;
    [SerializeField] private float maxSpeed;
    [SerializeField] private float maxStamina;

    public SaveData()
    {

    }
    public void FillData(PlayerMovement player)
    {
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
