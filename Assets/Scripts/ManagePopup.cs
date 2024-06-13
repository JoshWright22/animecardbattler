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
    public TMP_Text textName;
    public TMP_Text textHealth;
    public TMP_Text textDamage;
    public TMP_Text textExperience;
    public TMP_Text textLevel;
    public bool inCombat;
    private Vector2 anchorMin;
    private Vector2 anchorMax;
    private Vector2 pivot;

    private Vector2 position;

    public void Create(Card c, bool ic, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 position)
    {
        this.position = position;
        this.pivot = pivot;
        this.anchorMin = anchorMin;
        this.anchorMax = anchorMax;
        card = c;
        inCombat = ic;
    }

    void Start()
    {
        //popupRect.anchorMin = anchorMin;
        //popupRect.anchorMax = anchorMax;
        //popupRect.pivot = pivot;
        popupRect.anchoredPosition += position;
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
