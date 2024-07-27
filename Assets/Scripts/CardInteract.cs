using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;


public class CardInteract : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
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
    [HideInInspector]
    public Transform dropOnParent;
    public RectTransform cardRect;
    [SerializeField]
    private GameObject popupPrefab;
    private GameObject currentPopup;
    private GameObject popupParent;
    public bool beingHeld = false;
    public Animator cardAnim;
    private void Start() {
        inCombat = false;
        buymanager = GameObject.FindGameObjectWithTag("BuyManager").GetComponent<Buymanager>();
        imageObject.transform.localScale = new Vector3(Mathf.Sign( Random.Range (-1f,1f) ), 1, 1);
        popupParent = GameObject.FindGameObjectWithTag("PopupParent");
    }

    private void OnEnable()
    {
        this.cardAnim.SetTrigger("Open");
    }

    private float tilt;
    private void Update() {
        if (beingHeld)
        {
            transform.position = Input.mousePosition;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        //cardManager.pickup(card.location);
        beingHeld = true;
        parentAfterDrag = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        image.raycastTarget = false;
        parentAfterDrag.GetComponent<CardSlot>().cardInSlot = null;
        this.DestoryPopup();
    }

    public void OnDrag(PointerEventData eventData)
    {
        beingHeld = true;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dropOnParent == null)
        {
            //If it drop on anything reset parent
            transform.SetParent(parentAfterDrag);
        }
        else if(inShop && dropOnParent.tag == "CardSlot" && buymanager.gold >= this.card.price && dropOnParent.GetComponent<CardSlot>().canPlace(card))
        {
            //Buy cards from shop
            Debug.Log(this.card + " was taken out of shop");
            buymanager.buy(this.card);
            this.GetComponent<CardAnimationHandler>().InvertCard(false);
            this.GetComponent<CardAnimationHandler>().UnfreezeCard();
            parentAfterDrag.GetComponent<BuySlot>().isFrozen = false;
            this.inShop = false;
            if(dropOnParent.GetComponent<CardSlot>().cardInSlot != null && dropOnParent.GetComponent<CardSlot>().cardInSlot.experience + card.experience >= 3 && dropOnParent.GetComponent<CardSlot>().cardInSlot != this.card)
            {
                Debug.Log("BoundingSphere");
                buymanager.Bonus();
            }
            card = dropOnParent.GetComponent<CardSlot>().CombineCards(card);
            parentAfterDrag.GetComponent<CardSlot>().setCard(null);
            //Combine if dropped on a valid card
            if(dropOnParent.GetComponent<CardSlot>().cardInSlot != null)
            {
                dropOnParent.GetComponent<CardSlot>().setCard(card);
                cardRect.anchoredPosition = Vector3.zero;
                cardRect.sizeDelta = Vector2.zero;
                image.raycastTarget = true;
                beingHeld = false;
                Debug.Log(this.card + " was combined with and will be destoryed");
                Destroy(this.gameObject);
            }else
            {
                Debug.Log(this.card + " was not combined");
                dropOnParent.GetComponent<CardSlot>().setCard(card);
            }
            transform.SetParent(dropOnParent);
            this.GetComponentInParent<CardSlot>().cardInSlot = card;
            this.transform.GetComponentInParent<CardSlot>().OnBuyEffects();
            
        }else if(!inShop && dropOnParent.tag == "CardSlot" && dropOnParent.GetComponent<CardSlot>().canPlace(card))
        {
            //Move cards that aren't in shop
            Debug.Log(this.card + " was moved   ");
            if(dropOnParent.GetComponent<CardSlot>().cardInSlot != null && dropOnParent.GetComponent<CardSlot>().cardInSlot.experience + card.experience >= 3 && dropOnParent.GetComponent<CardSlot>().cardInSlot != this.card)
            {
                Debug.Log("U");
                buymanager.Bonus();
            }
            card = dropOnParent.GetComponent<CardSlot>().CombineCards(card);
            parentAfterDrag.GetComponent<CardSlot>().setCard(null);
            //Combine if dropped on a valid card
            if(dropOnParent.GetComponent<CardSlot>().cardInSlot != null)
            {
                dropOnParent.GetComponent<CardSlot>().setCard(card);
                cardRect.anchoredPosition = Vector3.zero;
                cardRect.sizeDelta = Vector2.zero;
                image.raycastTarget = true;
                beingHeld = false;
                Debug.Log(this.card + " was combined with and will be destoryed");
                Destroy(this.gameObject);
            }else
            {
                Debug.Log(this.card + " was not combined");
                dropOnParent.GetComponent<CardSlot>().setCard(card);
            }
            transform.SetParent(dropOnParent);
            this.GetComponentInParent<CardSlot>().cardInSlot = card;
        }else if(!inShop && dropOnParent.tag == "Trash")
        {
            //Dropped cards on trash
            parentAfterDrag.GetComponent<CardSlot>().despawnCard();
            buymanager.gold += card.level + 1;
            Destroy(this.gameObject);
        }else
        {
            //Otherwise reset parent
            transform.SetParent(parentAfterDrag);
            this.GetComponentInParent<CardSlot>().cardInSlot = card;
        }
        cardRect.anchoredPosition = Vector3.zero;
        cardRect.sizeDelta = Vector2.zero;
        image.raycastTarget = true;
        beingHeld = false;
    }

    public void AssignCard(Card cardInput){
        card = cardInput;
    }

    public void CreatePopup()
    {
        if(beingHeld)
        {
            return;
        }else
        {
            currentPopup = Instantiate(popupPrefab, this.gameObject.transform);
            currentPopup.GetComponent<ManagePopup>().Create(card, inCombat, this.gameObject.transform.parent.GetComponent<CardSlot>().anchorMin, this.gameObject.transform.parent.GetComponent<CardSlot>().anchorMax, this.gameObject.transform.parent.GetComponent<CardSlot>().pivot, this.gameObject.transform.parent.GetComponent<CardSlot>().popupPosition);
            currentPopup.transform.SetParent(transform.root);
            currentPopup.transform.transform.SetAsLastSibling();

        }
    }

    public void DestoryPopup()
    {
        Destroy(currentPopup);
    }

}

    
    

    