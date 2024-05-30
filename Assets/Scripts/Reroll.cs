using System.Collections;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine;

public class Reroll : MonoBehaviour, IPointerDownHandler
{
    [SerializeField]
    private Buymanager buyer;

    public void OnPointerDown (PointerEventData eventData) 
	{
		buyer.respawnAll();
	}
}
