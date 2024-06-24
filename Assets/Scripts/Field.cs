using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Kryz.CharacterStats;
using UnityEngine;

public class Field
{
    public Card[,] cardField = new Card[4, 3];
    public bool inCombat = false;
    public Card draggingCard;
    public CombatSlot[,] slotField = new CombatSlot[4, 3];
    public override string ToString()
    {
        string outString = "";
        for (int i = 0; i < cardField.GetLength(0); i++)
        {
            for (int j = 0; j < cardField.GetLength(1); j++)
            {
                if (cardField[i, j] != null)
                {
                    outString += "\t" + cardField[i, j] + " " + cardField[i, j].combatDamage.Value + " " + cardField[i, j].combatHealth.Value + "\t";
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
        cardField[loc.x, loc.y] = card;
        cardField[loc.x, loc.y].location = loc;
    }
    public Card GetCard(Vector2Int loc)
    {
        return cardField[loc.x, loc.y];
    }
    public void RemoveCard(Vector2Int loc)
    {
        cardField[loc.x, loc.y] = null;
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
                    slotField[i, j].destroyCard();
                }
            }
        }
        Debug.Log(this.ToString());
    }

    public void RowAttack(int row)
    {
        inCombat = true;
        ParseOnAttackEffects(cardField[0, row], 1);
        RemoveDead();
        ParseOnAttackEffects(cardField[1, row], 1);
        RemoveDead();
        ParseOnAttackEffects(cardField[2, row], -1);
        RemoveDead();
        ParseOnAttackEffects(cardField[3, row], -1);
        RemoveDead();
        Card attackerEnemy;
        Card attackerFriendly;
        if (cardField[1, row] != null)
        {
            attackerEnemy = cardField[1, row];
        }
        else
        {
            if(cardField[0, row] == null)
            {
                Debug.Log("No Cards in this row for enemies");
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
                Debug.Log("No Cards in this row for allies");
                return;
            }
            attackerFriendly = cardField[3, row];
        }
        Effect damageFromFriendly = new Effect
        {
            direction = attackerEnemy.location - attackerFriendly.location,
            combatDamage = new StatModifier(attackerFriendly.combatDamage.Value * -1, StatModType.Flat)
        };
        ApplyEffect(attackerFriendly.location, damageFromFriendly);
        Effect damageFromEnemy = new Effect
        {
            direction = attackerFriendly.location - attackerEnemy.location,
            combatDamage = new StatModifier(attackerEnemy.combatDamage.Value * -1, StatModType.Flat)
        };
        ApplyEffect(attackerEnemy.location, damageFromEnemy);
        RemoveDead();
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

    public int ParseOnBuyEffects(Card card, int gold)
    {
        if (card == null)
        {
            return gold;
        }
        if(card.onBuy() == null || card.location == null)
        {
            return gold;
        }
        Effect[] effects = card.onBuy();
        Vector2Int startingLocation = card.location;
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
            if (effect.combatDamageBuff != null)
            {
                cardField[targetLocation.x, targetLocation.y].combatDamage.AddModifier(effect.combatDamageBuff);
            }
            if (effect.combatHealthBuff != null)
            {
                cardField[targetLocation.x, targetLocation.y].combatHealth.AddModifier(effect.combatHealthBuff);
            }
        }else
        {
            if (effect.healthBuff != null)
            {
                cardField[targetLocation.x, targetLocation.y].Health.AddModifier(effect.healthBuff);
            }
            if (effect.damageBuff != null)
            {
                cardField[targetLocation.x, targetLocation.y].Damage.AddModifier(effect.damageBuff);
            }
        }
        Debug.Log(startingLocation + " Applied effects to: " + targetLocation); 
    }

    public Card UpdateCard(Vector2Int loc) {
        return cardField[loc.x, loc.y];
    }
}

