using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class BuySlot : MonoBehaviour, IDropHandler, IPointerDownHandler
{
    void Start() {
        spawnRandomCard();
    }
    [SerializeField]
    private GameObject cardObject;
    public bool isFrozen;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject data = eventData.pointerDrag;
        data.GetComponent<CardInteract>().dropOnParent = transform;
        if(transform.childCount > 0)
        {
            //data.GetComponent<CardInteract>().DroppedOn(this.gameObject.transform.GetChild(0));
        }
        else
        {
           
        }
        
    }

    public void spawnRandomCard()
    {
        if(!isFrozen)
        {
            foreach(Transform child in this.transform)
            {
                Destroy(child.gameObject);
            }
            Instantiate(cardObject, this.transform);
        }
        
    }

    public void OnPointerDown (PointerEventData eventData) 
	{
		if (eventData.button == PointerEventData.InputButton.Right) {
            isFrozen = !isFrozen;
        }
	}
}
