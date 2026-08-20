using UnityEngine;

// Slot 0 is the held item (drives the world object + the Held UI Animator,
// same as the old switchHeld() toggle did). Slots 1-3 are storage - swap any
// slot with any other by dragging (see InventorySlot), or hit F to swap the
// held item with slot 1 directly.
public class InventoryManager : MonoBehaviour
{
    [System.Serializable]
    public class ItemData
    {
        public string itemName;
        public Sprite icon;

        // Corrective rotation (degrees, Z axis) applied only to the UI icon -
        // these sprites are reused directly from the in-world equipped item,
        // which is often drawn sideways (e.g. facing left) rather than in a
        // reads-as-an-icon orientation. Leave 0 for sprites that are already
        // icon-shaped.
        public float iconRotationZ;

        // World object to activate while this item is held (e.g. Gun,
        // flashlight_0). Leave null for items with no world representation
        // yet (key items, anything picked up before it does something).
        public GameObject heldObject;

        // Drives the Held slot's Animator "ItemID" param (0 = nothing held).
        public int animItemId;
    }

    public const int SlotCount = 4;
    public const int HeldIndex = 0;

    public ItemData[] slots = new ItemData[SlotCount];
    public InventorySlot[] slotUI = new InventorySlot[SlotCount];
    public Animator heldAnimator;

    void Start()
    {
        ApplyHeldItem();
        RefreshUI();
    }

    public bool IsEmpty(int index)
    {
        return slots[index] == null;
    }

    public void SwapSlots(int a, int b)
    {
        if (a == b)
        {
            return;
        }

        (slots[a], slots[b]) = (slots[b], slots[a]);

        if (a == HeldIndex || b == HeldIndex)
        {
            ApplyHeldItem();
        }
        RefreshUI();
    }

    // Called by PlayerMovement on the F hotkey - swaps whatever's held with slot 1.
    public void HotkeySwap()
    {
        SwapSlots(HeldIndex, 1);
    }

    void ApplyHeldItem()
    {
        foreach (ItemData item in slots)
        {
            if (item != null && item.heldObject != null)
            {
                item.heldObject.SetActive(false);
            }
        }

        ItemData held = slots[HeldIndex];
        if (held != null && held.heldObject != null)
        {
            held.heldObject.SetActive(true);
        }

        if (heldAnimator != null)
        {
            heldAnimator.SetInteger("ItemID", held != null ? held.animItemId : 0);
        }
    }

    void RefreshUI()
    {
        for (int i = 0; i < slotUI.Length; i++)
        {
            if (slotUI[i] == null)
            {
                continue;
            }
            // The Held slot's icon is Animator-driven (same as before), not
            // a static sprite - only sync the plain storage slot icons here.
            if (i == HeldIndex)
            {
                continue;
            }
            ItemData item = slots[i];
            slotUI[i].SetIcon(item != null ? item.icon : null, item != null ? item.iconRotationZ : 0f);
        }
    }
}
