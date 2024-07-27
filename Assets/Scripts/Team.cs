using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft;
using Kryz.CharacterStats;
using Newtonsoft.Json;

[Serializable]
public class Team
{
    public int id;
    public int round;
    public Card[] totalCards = new Card[6];
    
    public Team(string b)
    {
        round = 0;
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

    public Team(string str, int r)
    {
        round = r;

        //TODO RANDOM TEAM GENERATION DO NOT LEAVE THIS FOR LIVE
        if (str == "random")
        {
            for (int i = 0; i < totalCards.Length; i++)
            {
                totalCards[i] = Card.Create(Card.CardType.Random);
            }
        }
    }

    public override string ToString()
    {
        string str = "";
        foreach(Card card in totalCards)
        {
            if (card != null)
            {
                str += card.toString() + "\n";
            }else
            {
                str += "NONE" + "\n";
            }
        }
        return str;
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
            round = team.round,
            totalCards = listJson,
            playerName = "",
            teamName = ""
        };
        return Newtonsoft.Json.JsonConvert.SerializeObject(json);
    }

    public static Team GetObject(string content)
    {       
        var jsonResult = JsonConvert.DeserializeObject(content).ToString();
        Team.RootJson root= JsonConvert.DeserializeObject<Team.RootJson>(jsonResult);
        Card[] cards = new Card[root.totalCards.Count];
        int i = 0;
        foreach (var item in root.totalCards)
        {
            if (item.cardtype != null && item.exists == true)
            {
                
                Card.CardType cardtype = (Card.CardType) Enum.Parse(typeof(Card.CardType), item.cardtype);
                cards[i] = Card.Create(cardtype);
                cards[i].Health = new CharacterStat(item.health);
                cards[i].Damage = new CharacterStat(item.damage);
                cards[i].level = item.level;
                cards[i].experience = item.experience;
            }
            i++;
        }
        return new Team(root.round, cards);
    }

    public class RootJson
    {
        public string playerName { get; set; }
        public string teamName { get; set; }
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
        public string statusEffect { get; set; }

        public TotalCard(int l, int e, int d, int h, string c)
        {
            level = l;
            experience = e;
            damage = d;
            health = h;
            cardtype = c;
            exists = true;
            statusEffect = "";
        }
        
        public TotalCard(bool e)
        {
            exists = false;
            
        }

        public TotalCard(){}
    }
}
