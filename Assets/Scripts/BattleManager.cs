using System;
using System.Collections;
using System.Collections.Generic;
using Kryz.CharacterStats;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    Team alliedTeam;
    Team enemyTeam;
    Field field = new Field();
    public List<CombatSlot> listOfSlots = new List<CombatSlot>();
    public GameObject rowOneCheckmark;
    public GameObject rowTwoCheckmark;
    public GameObject rowThreeCheckmark;

    // Start is called before the first frame update
    void Start()
    {
        if (CardData.currentEnemyTeam == null)
        {
            CardData.currentEnemyTeam = new Team("random", CardData.currentTeam.round);
        }
        int i = 0;
        int j = 0;
        alliedTeam = CardData.currentTeam;
        enemyTeam = CardData.currentEnemyTeam;
        foreach(var slot in listOfSlots)
        {
            if (CardData.currentEnemyTeam != null && slot.isEnemy)
            {
                slot.spawnCard( enemyTeam.totalCards[i]);
                i++;
            }else if(slot.isEnemy)
            {
                slot.cardInSlot = null;
                i++;
            }
            if (CardData.currentTeam != null && !slot.isEnemy)
            {
                slot.spawnCard(alliedTeam.totalCards[j]);
                j++;
            }else if(!slot.isEnemy)
            {
                slot.cardInSlot = null;
                j++;
            }
        }
        foreach (var slot in listOfSlots)
        {
            if (slot.cardInSlot != null)
            {
                slot.cardInSlot.combatDamage = new CharacterStat(slot.cardInSlot.Damage.Value);
                slot.cardInSlot.combatHealth = new CharacterStat(slot.cardInSlot.Health.Value);
            }
            
        }
        field.SetSlots(listOfSlots.ToArray());

        //Enable Checkmarks
        String[] combatResults = field.Combat();
        rowOneCheckmark.GetComponent<TMP_Text>().text = combatResults[0] + "!";
        rowTwoCheckmark.GetComponent<TMP_Text>().text = combatResults[1] + "!";
        rowThreeCheckmark.GetComponent<TMP_Text>().text = combatResults[2] + "!";   

        //Go to buy menu
        StartCoroutine(WaitCoroutine());
    }

    IEnumerator WaitCoroutine()
    {
        //Wait
        yield return new WaitForSeconds(10);

        CardData.currentEnemyTeam = null;

        //Go back to buy menu
        SceneManager.LoadScene("BuyMenu");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
