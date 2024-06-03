using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Team
{
    public int id;
    public int round;
    public Card[,] totalCards = new Card[2, 3];
    
    public Team(string b)
    {
        if (b == "random")
        {
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                totalCards[i, j] = Card.Create(Card.CardType.Random);
                }
            }
        }
    }

    public Team(){
        Guid guid = Guid.NewGuid();
        id = guid.GetHashCode();
    }

    public Team(int i, int r, Card[,] tc){
        id = i;
        round = r;
        totalCards = tc;
    }

    public Team(Card[,] tc){
        totalCards = tc;
        Guid guid = Guid.NewGuid();
        id = guid.GetHashCode();
    }

    public override string ToString()
    {
        return totalCards.ToString();
    }

}
