using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CombatCardInteract : MonoBehaviour
{
    public TMP_Text textName;
    public TMP_Text textHealth;
    public TMP_Text textDamage;
    public TMP_Text textExperience;
    public TMP_Text textLevel;
    [HideInInspector]
    public Card card;
    public void setCard(Card c){
        card = c;
    }
    private BattleManager battleManager;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        textName.text = card.Name;
        textLevel.text = card.level.ToString();
        textExperience.text = (card.experience - 1).ToString() + "/2";
        textDamage.text = card.combatDamage.Value.ToString();
        textHealth.text = card.combatHealth.Value.ToString();
    }
}
