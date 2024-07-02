using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft;

[Serializable]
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

    public static string GetJson(Team team)
    {
        List<TotalCard> listJson = new List<TotalCard>();
        foreach (Card card in team.totalCards)
        {
            if (card == null)
            {
                listJson.Add(new TotalCard(false));
            }else
            {
                listJson.Add(new TotalCard(card.level, card.experience, (int)card.Damage.Value, (int)card.Health.Value, card.Name));
            }
        }
        RootJson json = new RootJson
        {
            id = team.id,
            round = team.round,
            totalCards = listJson
        };
        return Newtonsoft.Json.JsonConvert.SerializeObject(json);
    }

    public class RootJson
    {
        public int id { get; set; }
        public int round { get; set; }
        public List<TotalCard> totalCards { get; set; }
    }

    public class TotalCard
    {
        public bool exists { get; set; }
        public int level { get; set; }
        public int experience { get; set; }
        public int damage { get; set; }
        public int health { get; set; }
        public string cardtype { get; set; }

        public TotalCard(int l, int e, int d, int h, string c)
        {
            level = l;
            experience = e;
            damage = d;
            health = h;
            cardtype = c;
            exists = true;
        }
        
        public TotalCard(bool e)
        {
            exists = false;
            
        }
    }

}
