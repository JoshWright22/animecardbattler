using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

public class Buymanager : MonoBehaviour
{
    public int gold = 0;
    [SerializeField]
    private BuySlot[] shopSlots = new BuySlot[5];
    public TMP_Text textGold;
    public TMP_Text textHealth;
    
    // public TMP_Text textDamage;
    void newRound()
    {
        gold += 10;
        
    }

    public void enterCombat()
    {
        foreach (CardSlot slot in shopSlots)
        {
            Team currentTeam = new Team();
            currentTeam.totalCards
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        newRound();
    }

    // Update is called once per frame
    void Update()
    {
        textGold.text = "Gold: " + gold.ToString();
    }

    public void respawnAll()
    {
        if (gold >= 1){
            gold -= 1;
            foreach (var slot in shopSlots)
            {
                slot.spawnRandomCard();
            }
        }
        
    }

    public void buy(Card card)
    {
        gold -= card.price;
    }
}
