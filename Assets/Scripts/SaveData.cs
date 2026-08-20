using UnityEngine;

public class SaveData
{
    [SerializeField] private float exp;
    [SerializeField] private float expToNextLVL;
    // Inventory contents (held item, storage slots) aren't part of the save
    // file yet - PlayerMovement no longer owns a single held-item id now that
    // InventoryManager handles it.
    [SerializeField] private float level;
    [SerializeField] private int droprate;
    [SerializeField] private float Maxhealth;
    [SerializeField] private float health;
    [SerializeField] private int DetecLevel;
    [SerializeField] private int PotenLevel;
    [SerializeField] private int FortLevel;
    [SerializeField] private int PaceLevel;
    [SerializeField] private int TechLevel;
    [SerializeField] private int ammoCount;
    [SerializeField] private int ammoStored;
    [SerializeField] private int ammoCapacity;
    [SerializeField] private float damagedealt;
    [SerializeField] private float baseSpeed;
    [SerializeField] private float sprintSpeed;
    [SerializeField] private float reloadWalkSpeed;
    [SerializeField] private float maxStamina;
    [SerializeField] private Vector3 position;

    // Which side of a door the player was on when this save was made, so
    // loading it puts them back there instead of just moving their transform
    // and leaving the wrong scene/interior active around them.
    [SerializeField] private bool inInterior;
    [SerializeField] private string doorId;
    [SerializeField] private string interiorKindName;

    public SaveData()
    {

    }
    public void FillData(PlayerMovement player)
    {
        this.exp = player.exp;
        this.expToNextLVL = player.expToNextLVL;
        this.level = player.level;
        this.droprate = player.droprate;
        this.Maxhealth = player.Maxhealth;
        this.health = player.health;
        this.DetecLevel = player.DetecLevel;
        this.PotenLevel = player.PotenLevel;
        this.FortLevel = player.FortLevel;
        this.PaceLevel = player.PaceLevel;
        this.TechLevel = player.TechLevel;
        this.ammoCount = player.ammoCount;
        this.ammoStored = player.ammoStored;
        this.ammoCapacity = player.ammoCapacity;
        this.damagedealt = player.damagedealt;
        this.baseSpeed = player.baseSpeed;
        this.sprintSpeed = player.sprintSpeed;
        this.reloadWalkSpeed = player.reloadWalkSpeed;
        this.maxStamina = player.maxStamina;
        this.position = player.transform.position;

        SceneTransitionManager stm = SceneTransitionManager.Instance;
        this.inInterior = stm != null && stm.IsInInterior;
        this.doorId = this.inInterior ? stm.CurrentDoorId : null;
        this.interiorKindName = (this.inInterior && stm.CurrentKind != null) ? stm.CurrentKind.name : null;
    }
    public void ReturnData(PlayerMovement player)
    {
        player.exp = this.exp;
        player.expToNextLVL = this.expToNextLVL;
        player.level = this.level;
        player.droprate = this.droprate;
        player.Maxhealth = this.Maxhealth;
        player.health = this.health;
        player.DetecLevel = this.DetecLevel;
        player.PotenLevel = this.PotenLevel;
        player.FortLevel = this.FortLevel;
        player.PaceLevel = this.PaceLevel;
        player.TechLevel = this.TechLevel;
        player.ammoCount = this.ammoCount;
        player.ammoStored = this.ammoStored;
        player.ammoCapacity = this.ammoCapacity;
        player.damagedealt = this.damagedealt;
        player.baseSpeed = this.baseSpeed;
        player.sprintSpeed = this.sprintSpeed;
        player.reloadWalkSpeed = this.reloadWalkSpeed;
        player.maxStamina = this.maxStamina;

        // Reconcile which side of a door the player should be on BEFORE
        // applying the saved position - both EnterInterior/ExitInterior place
        // the player somewhere (a door's spawn point), which this then
        // overrides with the exact saved position, working both ways:
        // loading an interior save while standing in the exterior, or an
        // exterior save while standing inside a generated interior.
        SceneTransitionManager stm = SceneTransitionManager.Instance;
        if (stm != null)
        {
            if (this.inInterior && !string.IsNullOrEmpty(this.doorId))
            {
                InteriorKind kind = stm.FindKindByName(this.interiorKindName);
                stm.EnterInterior(this.doorId, kind, "Game");
            }
            else if (stm.IsInInterior)
            {
                stm.ExitInterior(stm.CurrentDoorId, "Game");
            }
        }

        player.transform.position = this.position;
    }
}
