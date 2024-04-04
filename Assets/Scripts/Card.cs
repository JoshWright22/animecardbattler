using System.Collections;
using System.Collections.Generic;
using Kryz.CharacterStats;
using UnityEngine;

[System.Serializable]
public abstract class Card 
{
    public abstract string Name{ get; }
    public abstract string DisplayName{ get; }
    public CharacterStat Damage { get; set; }
    public CharacterStat Health { get; set; }
    public int Level;
    public virtual string promoteWithName{  get { return ""; } }
    public virtual string promoteToName{  get { return ""; } }
    public virtual void onStart(){
        Debug.Log("onStart was not overridden and run on:" + Name);
    }
    public virtual void onAttack(){
        Debug.Log("onAttack was not overridden and run on:" + Name);
    }
    public virtual void onBuy(){
        Debug.Log("onBuy was not overridden and run on:" + Name);
    }
}

public class ZeroTwo : Card
{
    public override string Name { get { return "Zero Two"; } }
    public override string DisplayName{ get { return "Two Zero"; } }
    public override string promoteWithName{  get { return "Ichigo"; } }
    public override string promoteToName{  get { return "!!!TODO!!!"; } }
}
