using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class DisplayNumber : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public int number;
    public TMP_Text text;
    public Transform popupParent;
    public bool showPopup = true;
    public bool highlight = false;

    private void Start() {
        this.gameObject.transform.SetParent(popupParent);
        if (!showPopup)
        {
            this.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        text.text = number.ToString();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        highlight = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        highlight = false;
    }
}
