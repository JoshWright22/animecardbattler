using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Team
{
    public int id;
    public int round;
    public Card[] totalCards = new Card[6];
    
    public Team(string b)
    {
        if (b == "random")
        {
            for (int i = 0; i < totalCards.Length; i++)
            {
                totalCards[i] = Card.Create(Card.CardType.Random);
            }
        }
    }

    public Team(){
        Guid guid = Guid.NewGuid();
        id = guid.GetHashCode();
    }

    public Team(int i, int r, Card[] tc){
        id = i;
        round = r;
        totalCards = tc;
    }

    public Team(int r, Card[] tc){
        round = r;
        totalCards = tc;
        Guid guid = Guid.NewGuid();
        id = guid.GetHashCode();
    }

    public override string ToString()
    {
        return totalCards.ToString();
    }

}
