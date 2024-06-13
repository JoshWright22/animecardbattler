using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Buymanager : MonoBehaviour
{
    public int gold;
    public int health = 10;
    [SerializeField]
    private BuySlot[] shopSlots = new BuySlot[5];
    [SerializeField]
    private CardSlot[] firstrowSlots = new CardSlot[3];
    [SerializeField]
    private CardSlot[] secondrowSlots = new CardSlot[3];
    [SerializeField]
    private CardSlot bonusSlotOne;
    [SerializeField]
    private CardSlot bonusSlotTwo;
    public TMP_Text textGold;
    public TMP_Text textHealth;
    [SerializeField]
    private Animator canvasAnim;

    void newRound()
    {
        gold += 11;
        respawnAll();
    }

    public void Bonus()
    {
        if(!canvasAnim.GetBool("BonusOut"))
        {
            canvasAnim.SetTrigger("OpenBonus");
            canvasAnim.SetBool("BonusOut", true);
            SpawnBonusCard();
        }else
        {
            SpawnBonusCard();
        }
    }

    private void SpawnBonusCard()
    {
        if(bonusSlotOne.cardInSlot == null && bonusSlotTwo.cardInSlot == null)
        {
            bonusSlotOne.spawnRandomCard();
        }else if(bonusSlotOne.cardInSlot != null && bonusSlotTwo.cardInSlot == null)
        {
            bonusSlotTwo.spawnRandomCard();
        }else if(bonusSlotOne.cardInSlot != null && bonusSlotTwo.cardInSlot != null)
        {
            foreach (var slot in shopSlots)
            {
                if (slot.cardInSlot != null)
                {
                    slot.spawnRandomCard();
                    return;
                }
            }
            bonusSlotOne.spawnRandomCard();
        }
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

    public void OpenLane(Card c, int i)
    {
        if (i == 1){
            if (!canvasAnim.GetBool("Lane1Open"))
            {
                canvasAnim.SetTrigger("OpenLane1");
                canvasAnim.SetBool("Lane1Open", true);
                secondrowSlots[0].gameObject.SetActive(true);
                secondrowSlots[0].spawnCard(c);
            }
        }else if (i == 2){
            if (!canvasAnim.GetBool("Lane2Open"))
            {
                canvasAnim.SetTrigger("OpenLane2");
                canvasAnim.SetBool("Lane2Open", true);
                secondrowSlots[1].gameObject.SetActive(true);
                secondrowSlots[1].spawnCard(c);
            }
        }else if (i == 3){
            if (!canvasAnim.GetBool("Lane3Open"))
            {
                canvasAnim.SetTrigger("OpenLane3");
                canvasAnim.SetBool("Lane3Open", true);
                secondrowSlots[2].gameObject.SetActive(true);
                secondrowSlots[2].spawnCard(c);
            }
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
        textHealth.text = "Health: " + health.ToString() + "/10";
    }

    public void respawnAll()
    {
        bonusSlotOne.despawnCard();
        bonusSlotTwo.despawnCard();
        bonusSlotOne.isBuyer = false;
        bonusSlotTwo.isBuyer = false;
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
