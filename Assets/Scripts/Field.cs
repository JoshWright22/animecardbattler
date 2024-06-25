using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Kryz.CharacterStats;
using UnityEngine;

public class Field
{
    public CardSlot[,] cardField = new CardSlot[4, 3];
    public CardSlot[,] extraCardSlots = new CardSlot[4, 3];
    public bool inCombat = false;
    public void SetSlots(CardSlot[] cf)
    {
        int i = 0;
        int j = 0;
        foreach (var slot in cf)
        {
            cardField [j, i] = slot;
            if(slot != null)
            {
                cardField [j, i].cardCordinates = new Vector2Int(j, i);
            }
            i++;
            if (i >= 3)
            {
                j++;
                i = 0;
            }
        }
    }
    
    public override string ToString()
    {
        string outString = "";
        for (int i = 0; i < cardField.GetLength(0); i++)
        {
            for (int j = 0; j < cardField.GetLength(1); j++)
            {
                if (cardField[i, j].cardInSlot != null)
                {
                    outString += "\t" + cardField[i, j].cardInSlot + " " + cardField[i, j].cardInSlot.combatDamage.Value + " " + cardField[i, j].cardInSlot.combatHealth.Value + "\t";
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
        cardField[loc.x, loc.y].spawnCard(card);
    }
    public Card GetCard(Vector2Int loc)
    {
        return cardField[loc.x, loc.y].cardInSlot;
    }
    public void RemoveCard(Vector2Int loc)
    {
        cardField[loc.x, loc.y].cardInSlot = null;
    }
    public void RemoveDead()
    {
        for (int i = 0; i < cardField.GetLength(0); i++)
        {
            for (int j = 0; j < cardField.GetLength(1); j++)
            {
                if (cardField[i, j].cardInSlot == null || cardField[i, j].cardInSlot.combatHealth.Value <= 0)
                {
                    cardField[i, j].despawnCard();
                }
            }
        }
        Debug.Log(this.ToString());
    }

    public string RowAttack(int row)
    {
        if (cardField[0, row].cardInSlot == null && cardField[1, row].cardInSlot == null && cardField[2, row].cardInSlot == null && cardField[3, row].cardInSlot == null)
        {
            return "Tie";
        }else if(cardField[0, row].cardInSlot == null && cardField[1, row].cardInSlot == null)
        {
            return "Win";
        }else if(cardField[2, row].cardInSlot == null && cardField[3, row].cardInSlot == null)
        {
            return "Loss";
        }
        inCombat = true;
        ParseOnAttackEffects(cardField[0, row].cardInSlot, 1);
        RemoveDead();
        ParseOnAttackEffects(cardField[1, row].cardInSlot, 1);
        RemoveDead();
        ParseOnAttackEffects(cardField[2, row].cardInSlot, -1);
        RemoveDead();
        ParseOnAttackEffects(cardField[3, row].cardInSlot, -1);
        RemoveDead();
        CardSlot attackerEnemy;
        CardSlot attackerFriendly;
        if (cardField[1, row].cardInSlot != null)
        {
            attackerEnemy = cardField[1, row];
        }
        else
        {
            if(cardField[0, row].cardInSlot == null)
            {
                Debug.Log("No Cards in this row for enemies");
                return "Win";
            }
            attackerEnemy = cardField[0, row];
        }
        if (cardField[2, row].cardInSlot != null)
        {
            attackerFriendly = cardField[2, row];
        }
        else
        {
            if(cardField[3, row].cardInSlot == null)
            {
                Debug.Log("No Cards in this row for allies");
                return "Loss";
            }
            attackerFriendly = cardField[3, row];
        }
        
        Effect damageFromFriendly = new Effect
        {
            direction = attackerEnemy.cardCordinates - attackerFriendly.cardCordinates,
            combatDamage = new StatModifier(attackerFriendly.cardInSlot.combatDamage.Value * -1, StatModType.Flat)
        };
        ApplyEffect(attackerFriendly.cardCordinates, damageFromFriendly);
        Effect damageFromEnemy = new Effect
        {
            direction = attackerFriendly.cardCordinates - attackerEnemy.cardCordinates,
            combatDamage = new StatModifier(attackerEnemy.cardInSlot.combatDamage.Value * -1, StatModType.Flat)
        };
        ApplyEffect(attackerEnemy.cardCordinates, damageFromEnemy);
        RemoveDead();
        inCombat = false;
        if (cardField[0, row].cardInSlot == null && cardField[1, row].cardInSlot == null && cardField[2, row].cardInSlot == null && cardField[3, row].cardInSlot == null)
        {
            return "Tie";
        }else if(cardField[0, row].cardInSlot == null && cardField[1, row].cardInSlot == null)
        {
            return "Win";
        }else if(cardField[2, row].cardInSlot == null && cardField[3, row].cardInSlot == null)
        {
            return "Loss";
        }else
        {
            return "";
        }
    }

    public string[] Combat()
    {
        extraCardSlots = cardField;
        bool attacking = true;
        string rowOne = "";
        string rowTwo = "";
        string rowThree = "";
        int i = 0;
        while (attacking && i < 1000)
        {
            if (rowOne == "")
            {
                rowOne = RowAttack(0);
            }
            if (rowTwo == "")
            {
                rowTwo = RowAttack(1);
            }
            if (rowThree == "")
            {
                rowThree = RowAttack(2);
            }
            if (rowOne != "" && rowTwo != "" && rowThree != "")
            {
                attacking = false;
            }
            Debug.Log("Row One: " + rowOne + "Row Two: " + rowTwo + "Row Three: " + rowThree);
            i++;
        }
        return new string[] { rowOne, rowTwo, rowThree};
    }

    public void ParseOnAttackEffects(Card card, int mod)
    {
        if (card == null)
        {
            return;
        }
        if(card.onAttack() == null || card.location == null)
        {
            return;
        }
        Effect[] effects = card.onAttack();
        Vector2Int startingLocation = card.location;
        foreach (var efct in effects)
        {
            efct.direction = new Vector2Int(efct.direction.x * mod, efct.direction.y * mod);
            ApplyEffect(startingLocation, efct);
        }
    }

    public int ParseOnBuyEffects(Vector2Int loc, int gold)
    {
        Debug.Log(loc +  " " + gold);
        if (loc == null)
        {
            return gold;
        }
        if(cardField[loc.x, loc.y].cardInSlot.onBuy() == null)
        {
            return gold;
        }
        Effect[] effects = cardField[loc.x, loc.y].cardInSlot.onBuy();
        Vector2Int startingLocation = loc;
        foreach (var efct in effects)
        {
            efct.direction = new Vector2Int(efct.direction.x * -1, efct.direction.y * -1);
            ApplyEffect(startingLocation, efct);
        }
        return gold;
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

        if(cardField[targetLocation.x, targetLocation.y].cardInSlot == null)
        {
            Debug.Log("Target Location has no Card.");
            return;
        }

        if(inCombat)
        {
            if (effect.combatDamage != null)
            {
                cardField[targetLocation.x, targetLocation.y].cardInSlot.combatHealth.AddModifier(effect.combatDamage);
            }
            if (effect.combatHeal != null)
            {
                cardField[targetLocation.x, targetLocation.y].cardInSlot.combatHealth.AddModifier(effect.combatHeal);
            }
            if (effect.combatDamageBuff != null)
            {
                cardField[targetLocation.x, targetLocation.y].cardInSlot.combatDamage.AddModifier(effect.combatDamageBuff);
            }
            if (effect.combatHealthBuff != null)
            {
                cardField[targetLocation.x, targetLocation.y].cardInSlot.combatHealth.AddModifier(effect.combatHealthBuff);
            }
        }else
        {
            if (effect.healthBuff != null)
            {
                cardField[targetLocation.x, targetLocation.y].cardInSlot.Health.AddModifier(effect.healthBuff);
            }
            if (effect.damageBuff != null)
            {
                cardField[targetLocation.x, targetLocation.y].cardInSlot.Damage.AddModifier(effect.damageBuff);
            }
        }
        Debug.Log(startingLocation + " Applied effects to: " + targetLocation); 
    }
}

