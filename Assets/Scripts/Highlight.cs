using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Highlight : MonoBehaviour,  IPointerEnterHandler, IPointerExitHandler
{
    public GameObject highlightPrefab;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Instantiate(highlightPrefab, this.transform);
        foreach(Transform child in this.transform)
        {
            if(child.tag == "Card")
            {
                child.GetComponent<CardInteract>().CreatePopup();
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        foreach(Transform child in this.transform)
        {
            if(child.tag == "Highlight")
            {
                Destroy(child.gameObject);
            }
        }
    }
}
