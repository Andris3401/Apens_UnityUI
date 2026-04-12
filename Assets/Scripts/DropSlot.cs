using UnityEngine;
using UnityEngine.EventSystems;

public class DropSlot : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        DraggableItem draggedItem = eventData.pointerDrag.GetComponent<DraggableItem>();

        if (draggedItem != null)
        {
            draggedItem.transform.SetParent(transform, true);

            RectTransform draggedRect = draggedItem.GetComponent<RectTransform>();
            draggedRect.anchoredPosition = Vector2.zero;

            draggedItem.droppedOnSlot = true;
        }
    }
}