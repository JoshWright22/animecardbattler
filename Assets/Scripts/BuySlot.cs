using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BuySlot : CardSlot, IDropHandler, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    public bool isFrozen;
    public GameObject freezeImage;
    public GameObject[] stars;
    public bool canFreeze = false;
    void OnEnable() {
        if(isBuyer)
        {
            if(cardInSlot != null)
            {
                spawnTierCard(this.cardInSlot.Rank);
            }
            if (attackPopup != null && healthPopup != null) {
                attackPopup.SetActive(true);
                healthPopup.SetActive(true);
            }
        }
    }

    private void OnDisable() {
        if (attackPopup != null && healthPopup != null) {
            attackPopup.SetActive(false);
            healthPopup.SetActive(false);
        }
    }

    private void Update() {
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].GetComponent<DisplayNumber>().star = true;
        }
        if (this.cardInSlot != null)
        {
            for (int i = 0; i < this.cardInSlot.Rank; i++)
            {
                stars[i].GetComponent<DisplayNumber>().star = false;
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
        if(this.cardInSlot == null)
        {
            UnfreezeCard();
            
        }else
        {
            if (isFrozen){
            FreezeCard();
            }else{
                UnfreezeCard();
            }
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

    }

    public void FreezeCard()
    {
        isFrozen = true;
        foreach(Transform child in this.transform)
        {
            if(child.tag == "Card")
            {
                child.GetComponent<CardAnimationHandler>().InvertCard(true);
                child.GetComponent<CardAnimationHandler>().FreezeCard();
            }
        }
        GetComponent<Image>().color = Color.black;
    }

    

    public void UnfreezeCard()
    {
        foreach(Transform child in this.transform)
        {
            if(child.tag == "Card")
            {
                child.GetComponent<CardAnimationHandler>().InvertCard(false);
                child.GetComponent<CardAnimationHandler>().UnfreezeCard();
            }
        }
        GetComponent<Image>().color = Color.white;
        isFrozen = false;
    }

    public override void spawnRandomCard()
    {
        if(!isFrozen)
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
            tempCard.GetComponent<CardInteract>().inShop = true;
            this.cardInSlot = tempCard.GetComponent<CardInteract>().card;
            
        }
    }

    public override void spawnTierCard(int rank)
    {
        if(!isFrozen)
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
    }

    public void OnPointerDown (PointerEventData eventData) 
	{
		if (eventData.button == PointerEventData.InputButton.Right && this.canFreeze) {
            Debug.Log("Attempt to freeze");
            bool thereisNoCard = false;
            foreach(Transform child in this.transform)
            {
                if(child.tag == "Card")
                {
                    thereisNoCard = false;
                    break;
                }
                thereisNoCard = true;
            }
            
            if(thereisNoCard){
                UnfreezeCard();
            }else{
                isFrozen = !isFrozen;
            }
            
        }
	}
}
