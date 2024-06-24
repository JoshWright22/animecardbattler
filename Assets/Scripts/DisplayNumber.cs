using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DisplayNumber : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public int number;
    public TMP_Text text;
    public Transform popupParent;
    public bool showPopup = true;
    public bool highlight = false;
    public Animator anim;
    public bool star;
    public Image image;

    private void Start() {
        if (!showPopup)
        {
            this.gameObject.SetActive(false);
        }
        //anim.Play("New Animation");
    }

    private void OnEnable() {
        anim.Play("New Animation");
    }

    public void LevelUp()
    {
        anim.Play("New Animation");
    }

    // Update is called once per frame
    void Update()
    {
        text.text = number.ToString();
        if (star)
        {
            this.image.enabled = false;
            this.text.enabled = false;
        }else{
            this.image.enabled = true;
            this.text.enabled = true;
        }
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
