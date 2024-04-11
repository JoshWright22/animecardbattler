using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardandShopManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //Establish the field and shop
        Field field = new Field();
        Effect effects = new Effect();
        field.AddCard(new Vector2Int(0,0), new ZeroTwo());
        field.AddCard(new Vector2Int(1,0), new Ichigo());
        field.AddCard(new Vector2Int(2,0), new ZeroTwo());
        field.AddCard(new Vector2Int(3,0), new Ichigo());
        Debug.Log(field.fieldString());
        field.RowAttack(0);
        field.RemoveCard(new Vector2Int(0,0));
        field.RemoveCard(new Vector2Int(2,0));
        Debug.Log(field.fieldString());
    }

    // Update is called once per frame
    void Update()
    {
        //
    }
}
