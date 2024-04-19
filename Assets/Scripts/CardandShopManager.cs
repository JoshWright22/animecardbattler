using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardandShopManager : MonoBehaviour
{
    [HideInInspector]
    public Field field = new Field();
    public GameObject[] fieldSlots = new GameObject[12];
    [HideInInspector]
    public enum CardPlaces{
        None,
        Shop,
        Field,
        Hand
    }

    public GameObject cardPrefab;

    // Start is called before the first frame update
    void Start()
    {
        field.AddCard(new Vector2Int(0, 0), Card.Create(Card.CardType.ZeroTwo));
    }

    // Update is called once per frame
    void Update()
    {
        //
    }

    public void PrintField()
    {
        Debug.Log(field.ToString());
    }


    public void CreateCard(CardPlaces place, Vector2Int pos, Card card)
    {
        switch (place)
        {
            case CardPlaces.None: 
                return;
            case CardPlaces.Shop:
                return;
            case CardPlaces.Field:
                field.AddCard(pos, Card.Create(card.type));
                
                Instantiate(cardPrefab);
                return;
            case CardPlaces.Hand:
            return;
            default:
                return;
        }
    }

    // public Card UpdateCard(CardPlaces place, Vector2Int pos, Card card) {
    //     switch (place)
    //     {
    //         case CardPlaces.None: 
    //             return;
    //         case CardPlaces.Shop:
    //             return;
    //         case CardPlaces.Field:
    //             field.AddCard(pos, Card.Create(card.type));
                
    //             //Instantiate(myPrefab, new Vector3(0, 0, 0), Quaternion.identity);
    //             return;
    //         case CardPlaces.Hand:
    //         return;
    //         default:
    //             return;
    //     }
    // }


    // public Card CombineCards(Card firstCard, Card secondCard)
    // {
    //     if (firstCard == null || secondCard == null)
    //     {
    //         return null;
    //     }
    //     if (firstCard.promoteWithName == secondCard.Name && secondCard.promoteWithName == firstCard.Name)
    //     {
    //         //Combine them
    //         return Card.Create(firstCard.promoteToName);
            
    //     }else
    //     {
    //         if (firstCard.Name != secondCard.Name)
    //         {
    //             return null;
    //         }
    //         //Pick highest and level them
    //         Card returnCard = Card.Create(firstCard.type);
    //         if (firstCard.Health.Value >= secondCard.Health.Value)
    //         {
    //             returnCard.Health = firstCard.Health;
    //         }
    //         else
    //         {
    //             returnCard.Health = secondCard.Health;
    //         }
    //         if (firstCard.Damage.Value >= secondCard.Damage.Value)
    //         {
    //             returnCard.Damage = firstCard.Damage;
    //         }
    //         else
    //         {
    //             returnCard.Damage = secondCard.Damage;
    //         }
    //         returnCard.experience = 
            
    //     }
    
        
    // }
    
}
