using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class XPandLevelUI : MonoBehaviour
{
    public Card card;
    public TMP_Text experience;
    public Animator anim;

    private void Update() {
        if (card != null) {
            experience.text = "Level: " + (card.level + 1).ToString(); 
            if (card.level == 2){

            }else if (card.level == 1){
                experience.text += "\n XP: " + card.experience.ToString();
            }
            else{
                experience.text += "\n XP: " + (card.experience - 1).ToString();
            }
        }else{
            experience.text = "";
        }
        
    }

    private void OnEnable() {
        anim.Play("New Animation");
    }

    public void LevelUp()
    {
        anim.Play("New Animation");
    }


}
