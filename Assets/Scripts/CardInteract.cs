using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CardInteract : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    [SerializeField]
    private RawImage image;
    [SerializeField]
    private CardandShopManager cardManager;
    [HideInInspector]
    public Transform parentAfterDrag;
    [HideInInspector]
    public Card card;

    public void OnBeginDrag(PointerEventData eventData)
    {
        //cardManager.pickup(card.location);
        parentAfterDrag = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        image.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        transform.SetParent(parentAfterDrag);
        image.raycastTarget = true;
    }

    private void Start() {
        
    }
}
