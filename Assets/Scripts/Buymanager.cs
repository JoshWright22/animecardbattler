using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Buymanager : MonoBehaviour
{
    public int gold = 0;
    public int health = 10;
    [SerializeField]
    private BuySlot[] shopSlots = new BuySlot[5];
    [SerializeField]
    private CardSlot[] firstrowSlots = new CardSlot[3];
    [SerializeField]
    private CardSlot[] secondrowSlots = new CardSlot[3];
    public TMP_Text textGold;
    public TMP_Text textHealth;
    
    // public TMP_Text textDamage;
    void newRound()
    {
        gold += 11;
        respawnAll();
    }

    public void enterCombat()
    {
            Team currentTeam = new Team();
            for (int j = 0; j < 3; j++)
            {
                currentTeam.totalCards[0, j] = firstrowSlots[j].getCard();
            }
            for (int j = 0; j < 3; j++)
            {
                currentTeam.totalCards[1, j] = secondrowSlots[j].getCard();
            }
            CardData.currentTeam = currentTeam;
            SceneManager.LoadScene("BattleMenu");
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
        textHealth.text = "Health: " + health.ToString() + "/10";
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
