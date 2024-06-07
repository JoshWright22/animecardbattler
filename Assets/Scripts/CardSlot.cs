using System.Collections;
using System.Collections.Generic;
using Kryz.CharacterStats;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardSlot : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    public bool isBuyer;
    public Vector2 cardCordinates;
    [SerializeField]
    public Card cardInSlot;
    public GameObject cardPrefab;
    public GameObject highlightPrefab;
    
    void Start() {
        if (isBuyer) {
            spawnRandomCard();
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
            foreach(Transform child in this.transform)
            {
                if(child.tag == "Card")
                {
                    Destroy(child.gameObject);
                }
            }
            if(card.Name == childCard.Name)
            {
                if (childCard.Damage.Value > card.Damage.Value)
                {
                    card.Damage = childCard.Damage;
                }
                if (childCard.Health.Value > card.Health.Value)
                {
                    card.Health = childCard.Health;
                }
                card.gainXP(childCard);
                card.Damage.AddModifier(new StatModifier(1, StatModType.Flat));
                card.Health.AddModifier(new StatModifier(1, StatModType.Flat));
                return card;
            }else if(childCard.promoteWithName == card.Name && card.promoteWithName == childCard.Name)
            {
                return Card.Create(card.promoteToName);
            }else{
                return card;
            }
        }
        
    }

    public virtual bool canPlace(Card card){
        foreach(Transform child in this.transform)
        {
            //Check if there is a card
            if(child.tag == "Card")
            {
                //If it can be combined return true
                if((child.GetComponent<CardInteract>().card.Name == card.Name || (child.GetComponent<CardInteract>().card.promoteWithName == card.Name && child.GetComponent<CardInteract>().card.Name == card.promoteWithName)) && card.canGainXP && child.GetComponent<CardInteract>().card.canGainXP)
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
        Instantiate(cardPrefab, this.transform).GetComponent<CardInteract>().card = Card.Create(Card.CardType.Random);
        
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
        Instantiate(cardPrefab, this.transform).GetComponent<CardInteract>().card = card;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Instantiate(highlightPrefab, this.transform);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        foreach(Transform child in this.transform)
        {
            if(child.tag == "Highlight")
            {
                Destroy(child.gameObject);
            }
        }
    }
}