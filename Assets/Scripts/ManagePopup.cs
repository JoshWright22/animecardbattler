using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ManagePopup : MonoBehaviour
{
    public Card card;
    [SerializeField]
    private RectTransform popupRect;
    [SerializeField]
    private float sizeMultiplyer;
    private int slotID;
    public TMP_Text textName;
    public TMP_Text textHealth;
    public TMP_Text textDamage;
    public TMP_Text textExperience;
    public TMP_Text textLevel;
    public bool inCombat;

    public void Create(Card c, float multi, int id, bool ic)
    {
        card = c;
        slotID = id;
        inCombat = ic;
    }

    // Update is called once per frame
    void Update()
    {
        textName.text = card.DisplayName;
        textLevel.text = card.level.ToString();
        textExperience.text = (card.experience - 1).ToString() + "/2";
        if (inCombat) {
            textDamage.text = card.combatDamage.Value.ToString();
            textHealth.text = card.combatHealth.Value.ToString();
        }else{
            textHealth.text = card.Health.Value.ToString();
            textDamage.text = card.Damage.Value.ToString();
        }
    }
}
