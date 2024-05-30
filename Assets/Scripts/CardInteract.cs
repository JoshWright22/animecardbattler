using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class CardInteract : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    [SerializeField]
    private Image image;
    [HideInInspector]
    public Transform parentAfterDrag;
    [HideInInspector]
    public Card card;
    [HideInInspector]
    public bool inCombat;
    public bool inShop;
    public TMP_Text textName;
    public TMP_Text textHealth;
    public TMP_Text textDamage;
    [SerializeField]
    private Buymanager buymanager;
    [HideInInspector]
    public Transform dropOnParent;

    private void Start() {
        card = Card.Create(Card.CardType.Random);
        inCombat = false;
        inShop = true;
        buymanager = GameObject.FindGameObjectWithTag("BuyManager").GetComponent<Buymanager>();
    }

    private void Update() {
        textName.text = card.Name;
        if (inCombat) {
            textDamage.text = card.combatDamage.Value.ToString();
            textHealth.text = card.combatHealth.Value.ToString();
        }else{
            textHealth.text = card.Health.Value.ToString();
            textDamage.text = card.Damage.Value.ToString();
        }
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
        if (dropOnParent == null)
        {
            transform.SetParent(parentAfterDrag);
        }
        else if(inShop && dropOnParent.tag == "CardSlot" && buymanager.gold >= this.card.price)
        {
            buymanager.buy(this.card);
            transform.SetParent(dropOnParent);
            this.inShop = false;
        }else if(!inShop && dropOnParent.tag == "CardSlot")
        {
            transform.SetParent(dropOnParent);
        }else
        {
            transform.SetParent(parentAfterDrag);
        }
        
        
        image.raycastTarget = true;
    }

    public void AssignCard(Card cardInput){
        card = cardInput;
    }
}
