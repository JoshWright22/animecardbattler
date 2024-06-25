using System;
using System.Collections;
using System.Collections.Generic;
using Kryz.CharacterStats;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

[System.Serializable]



public abstract class Card 
{
    public enum CardType{
        Random,
        None, 
        ZeroTwo, 
        Ichigo, 
        Strelitzia, 
        TutorialGirl
    }

    public static CardType[] rankOne = {
        CardType.ZeroTwo,
        CardType.TutorialGirl
    };
    public static CardType[] rankTwo = {
        CardType.Ichigo,
    };
    public static CardType[] rankThree;
    public static CardType[] rankFour;
    public static CardType[] rankFive;
    
    public static Card Create(CardType  cardType)
    {
        if(cardType == CardType.Random)
        {
            Array values = Enum.GetValues(typeof(CardType));
            System.Random random = new System.Random();
            CardType randomCardType = (CardType)values.GetValue(random.Next(values.Length));
            while(randomCardType == CardType.None || randomCardType == CardType.Random){
                randomCardType = (CardType)values.GetValue(random.Next(values.Length));
            }
            cardType = randomCardType;
        }

        switch (cardType)
        {
           case CardType.None: return new None();
           case CardType.ZeroTwo: return new ZeroTwo();
           case CardType.Ichigo: return new Ichigo();
           case CardType.Strelitzia: return new Strelitzia();
           case CardType.TutorialGirl: return new TutorialGirl();
           default: throw new ArgumentOutOfRangeException();
        }
    }

    public static Card CreateRank(int rank)
    {
        switch (rank)
        {
           case 1: return Card.Create(rankOne[Random.Range(0, rankOne.Length)]);
           case 2: return Card.Create(rankTwo[Random.Range(0, rankTwo.Length)]);
           case 3: return Card.Create(rankThree[Random.Range(0, rankThree.Length)]);
           case 4: return Card.Create(rankFour[Random.Range(0, rankFour.Length)]);
           case 5: return Card.Create(rankFive[Random.Range(0, rankFive.Length)]);
           default: return Card.Create(rankFive[Random.Range(0, rankFive.Length)]);
        }
    }

    public virtual bool IsImplimented{  get { return false; } }
    public abstract CardType type{ get; }
    public abstract string Name{ get; }
    public abstract string DisplayName{ get; }
    public abstract string Description{ get; }
    public abstract int Rank{ get; }
    //public abstract int imageNumber{ get; }
    public CharacterStat Damage { get; set; }
    public CharacterStat Health { get; set; }
    public CharacterStat combatDamage { get; set; }
    public CharacterStat combatHealth { get; set;}
    public Vector2Int location;
    public int level = 0;
    public int experience = 1;
    public bool canGainXP = false;
    public virtual int price{  get { return 3; } }
    public virtual string promoteWithName{  get { return ""; } }
    public virtual CardType promoteToName{  get { return CardType.None; } }
    public void gainXP(Card card)
    {
        if(!canGainXP)
        {
            return;
        }
        experience += card.experience + (card.level * 3) + (level * 3);
        level = 0;
        while(experience >= 3)
        {
            experience -= 3;
            level += 1;
        }
        if(level >= 2)
        {
            level = 2;
            experience = 3;
            canGainXP = false;
        }
    }
    public virtual Effect[] onStart(){
        Debug.Log("onStart was not overridden and run on:" + Name);
        return null;
    }
    public virtual Effect[] onAttack(){
        Debug.Log("onAttack was not overridden and run on:" + Name);
        return null;
    }
    public virtual Effect[] onBuy(){
        Debug.Log("onBuy was not overridden and run on:" + Name);
        return null;
    }
    public virtual Effect[] onDeath(){
        Debug.Log("onDeath was not overridden and run on:" + Name);
        return null;
    }
    public virtual Effect[] onSell(){
        Debug.Log("onSell was not overridden and run on:" + Name);
        return null;
    }
    public virtual Effect[] onLevelup(){
        Debug.Log("onLevelup was not overridden and run on:" + Name);
        return null;
    }
    
    public string toString()
    {
        if (Name == null || combatHealth == null || combatDamage == null)
        {
            return " None  0 0";
        }
        return " " + Name + " " + combatDamage.Value + " " + combatHealth.Value;
    }

}

public class None: Card
{
    public override bool IsImplimented{  get { return true; } } 
    public override CardType type{ get{ return CardType.None; } }
    public override string Name { get { return ""; } }
    public override string DisplayName{ get { return ""; } }
    public override string Description { get { return ""; } }
    public override int Rank { get { return 0; } }
    public override string promoteWithName{  get { return ""; } }
    //public override int imageNumber{ get { return 0; } }
    public override CardType promoteToName{  get { return CardType.None; } }
    public None()
    {
        canGainXP = false;
    }

}

public class ZeroTwo : Card
{
    public override bool IsImplimented{  get { return true; } } 
    public override CardType type{ get{ return CardType.ZeroTwo; } }
    public override string Name { get { return "Zero Two"; } }
    public override string DisplayName{ get { return "Two Zero"; } }
    public override string Description { get { return "<b>On Attack</b>: Deal 5 damage to <sprite name=\"ArrowTop\"><sprite name=\"ArrowTop\">"; } }
    public override string promoteWithName{  get { return "None"; } }
    public override int Rank { get { return 1; } }
    public override CardType promoteToName{  get { return CardType.Strelitzia; } }
    public ZeroTwo()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(5);
        this.Health = new CharacterStat(5);
        this.combatDamage = new CharacterStat(5);
        this.combatHealth = new CharacterStat(5);
    }

    public override Effect[] onAttack(){
        
        Effect[] effects = new Effect[1];
        effects[0] = new Effect
        {
            direction = new Vector2Int(2, 0),
            combatDamage = new StatModifier(-5, StatModType.Flat)
        };
        return effects;
    }
}

public class TutorialGirl : Card
{
    public override bool IsImplimented{  get { return true; } } 
    public override CardType type{ get{ return CardType.TutorialGirl; } }
    public override string Name { get { return "Tutorial Girl"; } }
    public override string DisplayName{ get { return "Tutorial Chan"; } }
    public override string Description { get { return "<b>On Buy</b>: Give 5 Health to <sprite name=\"ArrowLeft\"> and <sprite name=\"ArrowRight\">"; } }
    public override string promoteWithName{  get { return "None"; } }
    public override int Rank { get { return 1; } }
    public override CardType promoteToName{  get { return CardType.None; } }
    public TutorialGirl()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }

    public override Effect[] onBuy(){
        
        Effect[] effects = new Effect[2];
        effects[0] = new Effect
        {
            direction = new Vector2Int(0, 1),
            healthBuff = new StatModifier(5, StatModType.Flat)
        };
        effects[1] = new Effect
        {
            direction = new Vector2Int(0, -1),
            healthBuff = new StatModifier(5, StatModType.Flat)
        };
        return effects;
    }
}

public class Ichigo : Card
{
    public override bool IsImplimented{  get { return true; } } 
    public override CardType type{ get{ return CardType.Ichigo; } }
    public override string Name { get { return "Ichigo"; } }
    public override string DisplayName{ get { return "Ogichi"; } }
    public override string Description { get { return ""; } }
    public override string promoteWithName{  get { return "None"; } }
    public override int Rank { get { return 2; } }
    public override CardType promoteToName{  get { return CardType.Strelitzia; } }
    
    public Ichigo()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(10);
        this.Health = new CharacterStat(10);
        this.combatDamage = new CharacterStat(10);
        this.combatHealth = new CharacterStat(10);
    }
}

public class Strelitzia: Card
{
    public override bool IsImplimented{  get { return true; } } 
    public override CardType type{ get{ return CardType.Strelitzia; } }
    public override string Name { get { return "Strelitzia"; } }
    public override string DisplayName{ get { return "Sterlizzi"; } }
    public override string Description { get { return ""; } }
    public override string promoteWithName{  get { return "None"; } }
    public override int Rank { get { return 0; } }
    public override CardType promoteToName{  get { return CardType.None; } }
    
    public Strelitzia()
    {
        this.Damage = new CharacterStat(25);
        this.Health = new CharacterStat(25);
        this.combatDamage = new CharacterStat(25);
        this.combatHealth = new CharacterStat(25);
    }
}
