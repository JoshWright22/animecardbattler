using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatSlot : CardSlot
{
    public GameObject combatCardPrefab;
    public bool isEnemy;
    public override void spawnCard(Card card)
    {
        Debug.Log("Spawn Card: " + card);
        if(card == null)
        {
            return;
        }
        foreach(Transform child in this.transform)
        {
            if(child.tag == "Card")
            {
                Destroy(child.gameObject);
            }
        }
        Instantiate(combatCardPrefab, this.transform).GetComponent<CombatCardInteract>().card = card;
        this.cardInSlot = card;
    }

    public void destroyCard()
    {
        foreach(Transform child in this.transform)
        {
            if(child.tag == "Card")
            {
                Destroy(child.gameObject);
            }
        }
        Debug.Log("Destoryed: " + this.cardInSlot);
        this.cardInSlot = null;
    }
}
