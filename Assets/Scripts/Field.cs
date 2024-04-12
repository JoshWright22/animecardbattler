using System;
using System.Collections;
using System.Collections.Generic;
using Kryz.CharacterStats;
using UnityEngine;

public class Field
{
    public Card[,] cardField = new Card[4, 3];
    public bool inCombat = false;
    public Card draggingCard;
    public Card[] cardShop = new Card[6];
    public override string ToString()
    {
        string outString = "";
        for (int i = 0; i < cardField.GetLength(0); i++)
        {
            for (int j = 0; j < cardField.GetLength(1); j++)
            {
                if (cardField[i, j] != null)
                {
                    outString += "\t" + cardField[i, j].cardString() + "\t";
                }
                else{
                    outString += "\t" + " None  0 0" + "\t";
                }
            }
            outString += "\n";
        }
        return outString;
    }
    public void AddCard(Vector2Int loc, Card card)
    {
        if(cardField[loc.x, loc.y] != null)
        {
            throw new Exception(cardField[loc.x, loc.y] + " the card is already at: " + loc);
        }
        cardField[loc.x, loc.y] = card;
        cardField[loc.x, loc.y].location = loc;
    }
    public void RemoveCard(Vector2Int loc)
    {
        cardField[loc.x, loc.y] = null;
    }
    public void PickupCard(Vector2Int loc)
    {
        if(draggingCard != null)
        {
            throw new Exception("You cannot call pickup card when you already are carrying one.");
        }
        if(inCombat)
        {
            return;
        }
        draggingCard = cardField[loc.x, loc.y];
        RemoveCard(loc);

    }
    public void PlaceCard(Vector2Int loc){
        if(draggingCard == null)
        {
            throw new Exception("You cannot call place card when you are not carrying one.");
        }
        if(cardField[loc.x, loc.y] == draggingCard)
        {
            cardField[loc.x, loc.y].gainXP(1);
            draggingCard = null;
        }
        else{
            if(inCombat)
            {
                return;
            }
            AddCard(loc, draggingCard);
        }
        
    }
    public void RemoveDead()
    {
        for (int i = 0; i < cardField.GetLength(0); i++)
        {
            for (int j = 0; j < cardField.GetLength(1); j++)
            {
                if (cardField[i, j] == null || cardField[i, j].combatHealth.Value <= 0)
                {
                    cardField[i, j] = null;
                }
            }
        }
        Debug.Log(ToString());
    }

    public void RowAttack(int row)
    {
        inCombat = true;
        ParseEffects(cardField[0, row].location, cardField[0, row].onAttack(), 1);
        ParseEffects(cardField[1, row].location, cardField[1, row].onAttack(), 1);
        ParseEffects(cardField[2, row].location, cardField[2, row].onAttack(), -1);
        ParseEffects(cardField[3, row].location, cardField[3, row].onAttack(), -1);
        Card attackerEnemy;
        Card attackerFriendly;
        RemoveDead();
        if (cardField[1, row] != null)
        {
            attackerEnemy = cardField[1, row];
        }
        else
        {
            if(cardField[0, row] == null)
            {
                Debug.Log("No Cards in this row");
                return;
            }
            attackerEnemy = cardField[0, row];
        }
        if (cardField[2, row] != null)
        {
            attackerFriendly = cardField[2, row];
        }
        else
        {
            if(cardField[3, row] == null)
            {
                Debug.Log("No Cards in this row");
                return;
            }
            attackerFriendly = cardField[3, row];
        }
        Effect damageFromFriendly = new Effect();
        damageFromFriendly.direction = attackerEnemy.location - attackerFriendly.location;
        damageFromFriendly.combatDamage = new StatModifier(attackerFriendly.combatDamage.Value * -1, StatModType.Flat);
        ApplyEffect(attackerFriendly.location, damageFromFriendly);
        Effect damageFromEnemy = new Effect();
        damageFromEnemy.direction =  attackerFriendly.location - attackerEnemy.location;
        damageFromEnemy.combatDamage = new StatModifier(attackerEnemy.combatDamage.Value * -1, StatModType.Flat);
        ApplyEffect(attackerEnemy.location, damageFromEnemy);
        RemoveDead();
    }

    public void ParseEffects(Vector2Int startingLocation, Effect[] effects, int mod)
    {
        if(effects == null || startingLocation == null)
        {
            return;
        }
        foreach (var efct in effects)
        {
            efct.direction = new Vector2Int(efct.direction.x * mod, efct.direction.y * mod);
            ApplyEffect(startingLocation, efct);
        }
    }

    public void ApplyEffect(Vector2Int startingLocation, Effect effect)
    {
        if(effect == null)
        {
            return;
        }

        Vector2Int targetLocation = effect.direction + startingLocation;
        //Check if starting location and effect targeting location are valid
        if(startingLocation.x >= cardField.GetLength(0) || startingLocation.y >= cardField.GetLength(1) || startingLocation.x < 0 || startingLocation.y < 0)
        {
            Debug.Log("Starting Location was Invalid.");
            return;
        }
        if(targetLocation.x >= cardField.GetLength(0) || targetLocation.y >= cardField.GetLength(1) || targetLocation.x < 0 || targetLocation.y < 0)
        {
            Debug.Log("Target Location was Invalid.");
            return;
        }

        if(cardField[targetLocation.x, targetLocation.y] == null)
        {
            Debug.Log("Target Location has no Card.");
            return;
        }

        if(inCombat)
        {
            if (effect.combatDamage != null)
            {
                cardField[targetLocation.x, targetLocation.y].combatHealth.AddModifier(effect.combatDamage);
            }
            if (effect.combatHeal != null)
            {
                cardField[targetLocation.x, targetLocation.y].combatHealth.AddModifier(effect.combatHeal);
            }
            // cardField[targetLocation.x, targetLocation.y].combatDamage.AddModifier(effect.combatDamageBuff);
            // cardField[targetLocation.x, targetLocation.y].combatHealth.AddModifier(effect.combatHealthBuff);
            // cardField[targetLocation.x, targetLocation.y].Health.AddModifier(effect.healthBuff);
            // cardField[targetLocation.x, targetLocation.y].Damage.AddModifier(effect.damageBuff);
        }else
        {
            // cardField[targetLocation.x, targetLocation.y].Health.AddModifier(effect.healthBuff);
            // cardField[targetLocation.x, targetLocation.y].Damage.AddModifier(effect.damageBuff);
        }
        Debug.Log(startingLocation + " Applied effects to: " + targetLocation);
        
    }
}

