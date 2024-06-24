using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kryz.CharacterStats;

public class Effect
{
    public Vector2Int direction { get; set; }
    public StatModifier combatDamage { get ; set; }
    public StatModifier combatHeal { get; set; }
    public StatModifier combatDamageBuff { get; set; }
    public StatModifier combatHealthBuff { get; set; }
    public StatModifier healthBuff { get; set; }
    public StatModifier damageBuff { get; set; }
    public int goldGain { get; set; }
    public int experienceGain { get; set; }
    public override string ToString()
    {
        return "Direction: " + direction + " Effects: " + combatDamage + combatHeal + combatDamageBuff + combatHealthBuff + healthBuff + damageBuff;
    }
}
