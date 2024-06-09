using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Xml.Serialization;
using Unity.VisualScripting;

public class CardInteract : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private Image image;
    [SerializeField]
    private GameObject imageObject;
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
    public TMP_Text textExperience;
    public TMP_Text textLevel;
    [SerializeField]
    private Buymanager buymanager;
    [SerializeField]
    private CardImageManager imageManager;
    [HideInInspector]
    public Transform dropOnParent;
    public RectTransform cardRect;
    [SerializeField]
    private GameObject popupPrefab;
    private GameObject currentPopup;
    private GameObject popupParent;
    public bool beingHeld = false;

    private void Start() {
        inCombat = false;
        buymanager = GameObject.FindGameObjectWithTag("BuyManager").GetComponent<Buymanager>();
        imageManager = GameObject.FindGameObjectWithTag("CardImageManager").GetComponent<CardImageManager>();
        imageObject.transform.localScale = new Vector3(Mathf.Sign( Random.Range (-1f,1f) ), 1, 1);
        popupParent = GameObject.FindGameObjectWithTag("PopupParent");
    }

    private void Update() {
        image.sprite = imageManager.GetCardSprite(card);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        //cardManager.pickup(card.location);
        beingHeld = true;
        parentAfterDrag = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        image.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
        beingHeld = true;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dropOnParent == null)
        {
            transform.SetParent(parentAfterDrag);
        }
        else if(inShop && dropOnParent.tag == "CardSlot" && buymanager.gold >= this.card.price && dropOnParent.GetComponent<CardSlot>().canPlace(card))
        {
            Debug.Log(inShop);
            buymanager.buy(this.card);
            parentAfterDrag.GetComponent<BuySlot>().isFrozen = false;
            this.inShop = false;
            card = dropOnParent.GetComponent<CardSlot>().CombineCards(card);
            parentAfterDrag.GetComponent<CardSlot>().setCard(null);
            if(dropOnParent.GetComponent<CardSlot>().cardInSlot != null)
            {
                dropOnParent.GetComponent<CardSlot>().setCard(card);
                cardRect.anchoredPosition = Vector3.zero;
                cardRect.sizeDelta = Vector2.zero;
                image.raycastTarget = true;
                beingHeld = false;
                Destroy(this.gameObject);
            }else
            {
                dropOnParent.GetComponent<CardSlot>().setCard(card);
            }
            transform.SetParent(dropOnParent);
            
        }else if(!inShop && dropOnParent.tag == "CardSlot" && dropOnParent.GetComponent<CardSlot>().canPlace(card))
        {
            card = dropOnParent.GetComponent<CardSlot>().CombineCards(card);
            parentAfterDrag.GetComponent<CardSlot>().setCard(null);
            dropOnParent.GetComponent<CardSlot>().setCard(card);
            transform.SetParent(dropOnParent);
        }else
        {
            transform.SetParent(parentAfterDrag);
        }
        
        cardRect.anchoredPosition = Vector3.zero;
        cardRect.sizeDelta = Vector2.zero;
        image.raycastTarget = true;
        beingHeld = false;
    }

    public void AssignCard(Card cardInput){
        card = cardInput;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(beingHeld)
        {
            return;
        }else
        {
            currentPopup = Instantiate(popupPrefab, this.gameObject.transform);
            currentPopup.GetComponent<ManagePopup>().Create(card, this.gameObject.transform.parent.gameObject.GetComponent<RectTransform>().sizeDelta.x, 0, inCombat);
            currentPopup.transform.SetParent(popupParent.transform);
        }
        
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Destroy(currentPopup);
    }
}

    
    

    