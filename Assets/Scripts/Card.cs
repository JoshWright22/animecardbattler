using System.Collections;
using System.Collections.Generic;
using Kryz.CharacterStats;
using UnityEngine;

[System.Serializable]
public abstract class Card 
{
    public virtual bool IsImplimented{  get { return false; } }
    public abstract string Name{ get; }
    public abstract string DisplayName{ get; }
    public CharacterStat Damage { get; set; }
    public CharacterStat Health { get; set; }
    public CharacterStat combatDamage { get; set; }
    public CharacterStat combatHealth { get; set;}
    public Vector2Int location;
    public int level = 1;
    public int experience = 0;
    public virtual string promoteWithName{  get { return ""; } }
    public virtual string promoteToName{  get { return ""; } }
    public void gainXP(int i)
    {
        int tempExperience = experience + i;
        experience = tempExperience % 3;
        level = tempExperience / 3 + 1;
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
    public string cardString()
    {
        if (Name == null || combatHealth == null || combatDamage == null)
        {
            return " None  0 0";
        }
        return " " + Name + " " + combatDamage.Value + " " + combatHealth.Value;
    }

}

public class ZeroTwo : Card
{
    public override bool IsImplimented{  get { return true; } } 
    public override string Name { get { return "Zero Two"; } }
    public override string DisplayName{ get { return "Two Zero"; } }
    public override string promoteWithName{  get { return "Ichigo"; } }
    public override string promoteToName{  get { return "!!!TODO!!!"; } }
    
    public ZeroTwo()
    {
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

public class Ichigo : Card
{
    public override bool IsImplimented{  get { return true; } } 
    public override string Name { get { return "Ichigo"; } }
    public override string DisplayName{ get { return "Ogichi"; } }
    public override string promoteWithName{  get { return "Zero Two"; } }
    public override string promoteToName{  get { return "!!!TODO!!!"; } }
    
    public Ichigo()
    {
        this.combatDamage = new CharacterStat(10);
        this.combatHealth = new CharacterStat(10);
    }
}
