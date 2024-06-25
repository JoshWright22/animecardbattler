using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Kryz.CharacterStats;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardSlot : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    public bool isBuyer;
    public Vector2Int cardCordinates;
    [SerializeField]
    public Card cardInSlot;
    public String cardName;
    public GameObject cardPrefab;
    public GameObject highlightPrefab;
    public GameObject tempCard;
    public Vector2 anchorMin;
    public Vector2 anchorMax;
    public Vector2 pivot;
    public Vector2 popupPosition;
    public bool isOpen;
    public GameObject attackPopup;
    public GameObject healthPopup;
    public GameObject xp;
    public bool highlightisenabled = false;
    public bool mouseonthis = false;
    public Buymanager buymanager;
    void Start() {
        if(GameObject.FindGameObjectsWithTag("BuyManager").Length == 1)
        {
            buymanager = GameObject.FindGameObjectWithTag("BuyManager").GetComponent<Buymanager>();
        }
        
    }

    private void Update() {
        if (cardInSlot != null)
        {
            cardName = this.cardInSlot.toString();
        }else{
            cardName = "None";
        }
        if (attackPopup != null && healthPopup != null) {
            
            if(cardInSlot == null)
            {
                attackPopup.SetActive(false);
                healthPopup.SetActive(false);
            }else
            {
                attackPopup.SetActive(true);
                healthPopup.SetActive(true);
                attackPopup.GetComponent<DisplayNumber>().number = (int)this.cardInSlot.Damage.Value;
                healthPopup.GetComponent<DisplayNumber>().number = (int)this.cardInSlot.Health.Value;
            }
        }
        if (xp != null) {
            
            xp.GetComponent<XPandLevelUI>().card = cardInSlot;
            if(cardInSlot == null)
            {
                xp.SetActive(false);
            }else
            {
                xp.SetActive(true);
            }
        }
        if (attackPopup != null && healthPopup != null) {
            if((mouseonthis || attackPopup.GetComponent<DisplayNumber>().highlight || healthPopup.GetComponent<DisplayNumber>().highlight) && !highlightisenabled)
            {
                Instantiate(highlightPrefab, this.transform);
                foreach(Transform child in this.transform)
                {
                    if(child.tag == "Card")
                    {
                        child.GetComponent<CardInteract>().CreatePopup();
                    }
                }
                highlightisenabled = true;
            }else if(!mouseonthis && !attackPopup.GetComponent<DisplayNumber>().highlight && !healthPopup.GetComponent<DisplayNumber>().highlight && highlightisenabled){
                highlightisenabled = false;
                foreach(Transform child in this.transform)
                {
                    if(child.tag == "Highlight")
                    {
                        Destroy(child.gameObject);
                    }
                    if(child.tag == "Card")
                    {
                        child.GetComponent<CardInteract>().DestoryPopup();
                    }
                }
            }
        }else{
            if(mouseonthis  && !highlightisenabled)
            {
                Instantiate(highlightPrefab, this.transform);
                highlightisenabled = true;
            }else if(!mouseonthis && highlightisenabled){
                highlightisenabled = false;
                foreach(Transform child in this.transform)
                {
                    if(child.tag == "Highlight")
                    {
                        Destroy(child.gameObject);
                    }
                }
            }
        }
    }

    private void LateUpdate(){
        if (attackPopup != null && healthPopup != null) {
            
            if(cardInSlot == null)
            {
                attackPopup.SetActive(false);
                healthPopup.SetActive(false);
            }else
            {
                attackPopup.GetComponent<DisplayNumber>().number = (int)this.cardInSlot.Damage.Value;
                healthPopup.GetComponent<DisplayNumber>().number = (int)this.cardInSlot.Health.Value;
            }
        }
    }

    private void OnEnable() {
        if (attackPopup != null && healthPopup != null) {
            if(cardInSlot == null)
            {
                attackPopup.SetActive(false);
                healthPopup.SetActive(false);
            }else
            {
                attackPopup.SetActive(true);
                healthPopup.SetActive(true);
            }
        }
    }

    public Card getCard()
    {
        if (cardPrefab == null) {
            return null;
        }
        return cardInSlot;
    }

    public void setCard(Card card)
    {
        cardInSlot = card;
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject data = eventData.pointerDrag;
        data.GetComponent<CardInteract>().dropOnParent = transform;
    }

    public virtual Card CombineCards(Card card)
    {
        
        Card childCard = null;
        bool thereisNoCard = true;
        this.xp.GetComponent<XPandLevelUI>().LevelUp();
        this.attackPopup.GetComponent<DisplayNumber>().LevelUp();
        this.healthPopup.GetComponent<DisplayNumber>().LevelUp();
        foreach(Transform child in this.transform)
        {
            if(child.tag == "Card")
            {
                childCard = child.GetComponent<CardInteract>().card;
                thereisNoCard = false;
                break;
            }
        }
        if(thereisNoCard || childCard == null){
            return card;
        }else{
            if(card.Name == childCard.Name)
            {
                if (childCard.Damage.Value < card.Damage.Value)
                {
                    childCard.Damage = card.Damage;
                }
                if (childCard.Health.Value < card.Health.Value)
                {
                    childCard.Health = card.Health;
                }
                childCard.gainXP(card);
                childCard.Damage.AddModifier(new StatModifier(1, StatModType.Flat));
                childCard.Health.AddModifier(new StatModifier(1, StatModType.Flat));
                return childCard;
            }else{
                return card;
            }
        }
        
    }
    public void OnLevelEffects(){
        
    }


    public void OnBuyEffects(){
        this.buymanager.BuyTrigger(this.cardCordinates);
    }

    public virtual bool canPlace(Card card){
        foreach(Transform child in this.transform)
        {
            //Check if there is a card
            if(child.tag == "Card")
            {
                //If it can be combined return true
                if((child.GetComponent<CardInteract>().card.Name == card.Name) && card.canGainXP && child.GetComponent<CardInteract>().card.canGainXP && child.GetComponent<CardInteract>().card.level < 3 && card.level < 3 )
                {
                    return true;
                }else{
                    return false;
                }
            }
        }
        //Return true if there is no card
        return true;
    }

    public virtual void spawnRandomCard()
    {
        foreach(Transform child in this.transform)
        {
            if(child.tag == "Card")
            {
                Destroy(child.gameObject);
            }
        }
        tempCard = Instantiate(cardPrefab, this.transform);
        tempCard.GetComponent<CardInteract>().card = Card.Create(Card.CardType.Random);
        tempCard.GetComponent<CardInteract>().inShop = false;
        this.cardInSlot = tempCard.GetComponent<CardInteract>().card;
        
    }

    public virtual void spawnTierCard(int rank)
    {
        foreach(Transform child in this.transform)
        {
            if(child.tag == "Card")
            {
                Destroy(child.gameObject);
            }
        }
        tempCard = Instantiate(cardPrefab, this.transform);
        tempCard.GetComponent<CardInteract>().card = Card.CreateRank(rank);
        tempCard.GetComponent<CardInteract>().inShop = true;
        this.cardInSlot = tempCard.GetComponent<CardInteract>().card;
    }

    public virtual void spawnCard(Card card)
    {
        if(card == null)
        {
            return;
        }
        foreach(Transform child in this.transform)
        {
            if(child.tag == "Card")
            {
                Destroy(child.gameObject);
            }
        }
        this.cardInSlot = card;
        Instantiate(cardPrefab, this.transform).GetComponent<CardInteract>().card = card;
    }

    public virtual void despawnCard()
    {
        foreach(Transform child in this.transform)
        {
            if(child.tag == "Card")
            {
                Destroy(child.gameObject);
            }
        }
        this.cardInSlot = null;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        mouseonthis = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        mouseonthis = false;
    }
}