using System.Collections;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine;

public class Reroll : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private Buymanager buyer;
    public GameObject highlightPrefab;
    public Animator animator;
    public ParticleSystem particles;

    public void OnPointerDown (PointerEventData eventData) 
	{
		if (eventData.button == PointerEventData.InputButton.Left)
        {
            buyer.respawnAll();
        }
        animator.Play("Pop");
	}

    public void OnPointerEnter(PointerEventData eventData)
    {
        Instantiate(highlightPrefab, this.transform);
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
