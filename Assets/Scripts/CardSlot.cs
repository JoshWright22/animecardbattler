using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardSlot : MonoBehaviour, IDropHandler
{
    public Vector2 cardCordinates;
    public void OnDrop(PointerEventData eventData)
    {
        GameObject data = eventData.pointerDrag;
        data.GetComponent<CardInteract>().parentAfterDrag = transform;
        if(transform.childCount > 0)
        {
            //data.GetComponent<CardInteract>().DroppedOn(this.gameObject.transform.GetChild(0));
        }
        else
        {
           
        }
        
    }
}
