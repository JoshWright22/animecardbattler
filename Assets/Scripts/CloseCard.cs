using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloseCard : MonoBehaviour
{
    public Animator cardAnim;
    private void OnEnable() {
        if (cardAnim != null) 
        {
            cardAnim.SetTrigger("Close");
        }
        
    }
}
