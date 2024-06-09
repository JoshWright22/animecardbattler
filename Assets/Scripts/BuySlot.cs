using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class BuySlot : CardSlot, IDropHandler, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    public bool isFrozen;
    public GameObject freezeImage;
    void Start() {
        //spawnRandomCard();
    }

    private void Update() {
        if (isFrozen){
            freezeImage.SetActive(true);
        }else{
            freezeImage.SetActive(false);
        }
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
            tempCard.GetComponent<CardInteract>().inShop = false;
        }
    }

    public void OnPointerDown (PointerEventData eventData) 
	{
		if (eventData.button == PointerEventData.InputButton.Right) {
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
                isFrozen = false;
            }else{
                isFrozen = !isFrozen;
            }
            
        }
	}
}
