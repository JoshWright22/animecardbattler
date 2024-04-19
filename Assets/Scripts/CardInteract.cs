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
    [HideInInspector]
    public bool isInShop;
    public Text textName;
    public Text textHealth;
    public Text textDamage;

    private void Start() {
        cardManager = GameObject.FindGameObjectWithTag("ShopAndFieldManager").GetComponent<CardandShopManager>();
    }

    private void Update() {
        // textName.text = card.Name;
        // textHealth.text = card.Health.Value.ToString();
        // textDamage.text = card.Damage.Value.ToString();
    }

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
        if (isInShop)
        {

        }
        transform.SetParent(parentAfterDrag);
        image.raycastTarget = true;
    }

    public void AssignCard(Card cardInput){
        card = cardInput;
    }
}
