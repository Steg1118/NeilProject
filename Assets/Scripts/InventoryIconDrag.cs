using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// Lives on a slot's icon child (not the slot itself - slot frames are fixed,
// permanent, non-overlapping boxes, see InventorySlot). Dragging spawns a
// temporary ghost sprite in dragLayer that follows the cursor and is
// discarded on release; the icon this is attached to never actually moves.
// The real swap happens in InventorySlot.OnDrop (index-based, via
// InventoryManager.SwapSlots + RefreshUI), so a drop on empty space just
// leaves everything exactly where it was.
public class InventoryIconDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public InventorySlot slot;
    public Transform dragLayer;

    Image icon;
    RectTransform ghost;

    void Awake()
    {
        icon = GetComponent<Image>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (slot == null || !slot.draggable || slot.manager.IsEmpty(slot.slotIndex))
        {
            eventData.pointerDrag = null;
            return;
        }

        GameObject go = new GameObject("DragGhost", typeof(RectTransform));
        go.transform.SetParent(dragLayer, false);
        go.transform.SetAsLastSibling();

        ghost = (RectTransform)go.transform;
        RectTransform iconRect = (RectTransform)transform;
        ghost.sizeDelta = iconRect.rect.size;
        ghost.position = iconRect.position;

        Image ghostImage = go.AddComponent<Image>();
        ghostImage.sprite = icon.sprite;
        ghostImage.preserveAspect = true;
        ghostImage.raycastTarget = false;
        ghostImage.rectTransform.localRotation = icon.rectTransform.localRotation;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (ghost != null)
        {
            ghost.position = eventData.position;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (ghost != null)
        {
            Destroy(ghost.gameObject);
            ghost = null;
        }
    }
}
