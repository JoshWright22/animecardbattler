using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardAnimationHandler : MonoBehaviour
{
    [SerializeField]
    private Animator cardAnim;
    [SerializeField]
    private AnimatorOverrideController animController;
    [SerializeField]
    private Material invTexture;
    [SerializeField]
    private Image cardImage;
    [SerializeField]
    private CardInteract cardInteract;

    private void OnEnable() {
        if(cardInteract.card != null) {
            animController = Resources.Load(cardInteract.card.Name + "Override", typeof(AnimatorOverrideController)) as AnimatorOverrideController;
            if (animController != null) {
                cardAnim.runtimeAnimatorController = animController;
                Debug.Log("Enabled animation of: " + cardInteract.card.Name + " in slot: " + this.gameObject.transform.parent.name);
            }
        }
        OpenCard();
    }

    private void Start() {
        OnEnable();
    }

    public void CloseCard()
    {
        cardAnim.SetTrigger("Close");
    }

    public void OpenCard()
    {
        cardAnim.SetTrigger("Close");
    }

    public void FreezeCard()
    {
        cardAnim.speed = 0;
    }

    public void UnfreezeCard()
    {
        cardAnim.speed = 1;
    }

    public void InvertCard(bool inv)
    {
        if (inv == true)
        {
            cardImage.material = invTexture;
        }
        else
        {
            cardImage.material = null;
        }
        
    }
}
