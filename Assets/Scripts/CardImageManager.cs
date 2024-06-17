using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardImageManager : MonoBehaviour
{
    [SerializeField] private Sprite[] cardSprites;
    public Sprite GetCardSprite(Card card)
    {
        Debug.Log(this.gameObject.name);
        switch (card.type)
        {
           case Card.CardType.None: return cardSprites[0];
           case Card.CardType.ZeroTwo: return cardSprites[1];
           case Card.CardType.Ichigo: return cardSprites[2];
           case Card.CardType.Strelitzia: return cardSprites[3];
           case Card.CardType.TutorialGirl: return cardSprites[4];
           default: return cardSprites[0];
        }
        
    }
}
