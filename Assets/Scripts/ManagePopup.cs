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
    public TMP_Text textExperience;
    public TMP_Text textLevel;
    public TMP_Text textDescription;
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
        if (card.level == 0)
        {
            textDescription.text = card.DescriptionRankOne;
        } else if (card.level == 1)
        {
            textDescription.text = card.DescriptionRankTwo;
        }else if (card.level == 2)
        {
            textDescription.text = card.DescriptionRankThree;
        }
        
    }
}
