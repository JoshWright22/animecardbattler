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
    public int round = 0;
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
    public TMP_Text textRound;
    [SerializeField]
    private Animator canvasAnim;

    void newRound()
    {
        gold += 11;
        round++;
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

    public void CloseLanes()
    {
        if ((firstrowSlots[0].cardInSlot == null || secondrowSlots[0].cardInSlot == null) && canvasAnim.GetBool("Lane1Open"))
        {
            if (firstrowSlots[0].cardInSlot == null && secondrowSlots[0].cardInSlot != null)
            {
                firstrowSlots[0].spawnCard(secondrowSlots[0].cardInSlot);
                secondrowSlots[0].despawnCard();
                canvasAnim.SetTrigger("CloseLane1");
                canvasAnim.SetBool("Lane1Open", false);
            }else if(secondrowSlots[0].cardInSlot == null && firstrowSlots[0].cardInSlot != null)
            {
                canvasAnim.SetTrigger("CloseLane1");
                canvasAnim.SetBool("Lane1Open", false);
            }
        }
        if ((firstrowSlots[1].cardInSlot == null || secondrowSlots[1].cardInSlot == null) && canvasAnim.GetBool("Lane2Open"))
        {
            if (firstrowSlots[1].cardInSlot == null && secondrowSlots[1].cardInSlot != null)
            {
                firstrowSlots[1].spawnCard(secondrowSlots[1].cardInSlot);
                secondrowSlots[1].despawnCard();
                canvasAnim.SetTrigger("CloseLane2");
                canvasAnim.SetBool("Lane2Open", false);
            }else if(secondrowSlots[1].cardInSlot == null && firstrowSlots[1].cardInSlot != null)
            {
                canvasAnim.SetTrigger("CloseLane2");
                canvasAnim.SetBool("Lane2Open", false);
            }
        }
        if ((firstrowSlots[2].cardInSlot == null || secondrowSlots[2].cardInSlot == null) && canvasAnim.GetBool("Lane3Open"))
        {
            if (firstrowSlots[2].cardInSlot == null && secondrowSlots[2].cardInSlot != null)
            {
                firstrowSlots[2].spawnCard(secondrowSlots[2].cardInSlot);
                secondrowSlots[2].despawnCard();
                canvasAnim.SetTrigger("CloseLane3");
                canvasAnim.SetBool("Lane3Open", false);
            }else if(secondrowSlots[2].cardInSlot == null && firstrowSlots[1].cardInSlot != null)
            {
                canvasAnim.SetTrigger("CloseLane3");
                canvasAnim.SetBool("Lane3Open", false);
            }
        }
        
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
        textRound.text = "Round: " + round.ToString();
        CloseLanes();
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
