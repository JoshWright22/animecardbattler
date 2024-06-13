using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardAnimationHandler : MonoBehaviour
{
    [SerializeField]
    private Animator cardAnim;
    [SerializeField]
    private Material invTexture;
    [SerializeField]
    private Image cardImage;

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
