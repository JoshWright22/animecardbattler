using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Buymanager : MonoBehaviour
{
    private int gold = 0;
    [SerializeField]
    private CardSlot[] shopSlots = new CardSlot[5];

    void newRound()
    {
        gold += 10;
    }
    // Start is called before the first frame update
    void Start()
    {
        newRound();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
