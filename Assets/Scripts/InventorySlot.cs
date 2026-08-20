using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// A slot's frame never moves and never overlaps another slot - it's a fixed,
// permanent drop target. Dragging is done by the item's icon (see
// InventoryIconDrag, on the "Icon" child) which follows the cursor as a
// temporary ghost; dropping it here swaps slot contents by index. The Held
// slot is a drop target like any other but isn't draggable FROM (its icon is
// Animator-driven, not a static sprite).
public class InventorySlot : MonoBehaviour, IDropHandler
{
    public int slotIndex;
    public bool draggable = true;
    public InventoryManager manager;

    // The slot's own Image is the always-visible background frame (so empty
    // slots are still visible as slots); icon is a separate child Image for
    // the item sprite, shown/hidden independently.
    public Image icon;

    public void SetIcon(Sprite sprite, float iconRotationZ)
    {
        if (icon == null) return;
        icon.sprite = sprite;
        icon.enabled = sprite != null;
        icon.rectTransform.localRotation = Quaternion.Euler(0f, 0f, iconRotationZ);
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null)
        {
            return;
        }

        InventoryIconDrag source = eventData.pointerDrag.GetComponent<InventoryIconDrag>();
        if (source != null && source.slot != null && source.slot != this)
        {
            manager.SwapSlots(source.slot.slotIndex, slotIndex);
        }
    }
}
