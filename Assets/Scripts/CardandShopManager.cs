using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardandShopManager : MonoBehaviour
{
    public Field field;
    
    // Start is called before the first frame update
    void Start()
    {
        //Establish the field and shop
        field = new Field();
        Effect effects = new Effect();
        field.AddCard(new Vector2Int(0,0), new ZeroTwo());
        field.AddCard(new Vector2Int(1,0), new Ichigo());
        field.AddCard(new Vector2Int(2,0), new Ichigo());
        field.AddCard(new Vector2Int(3,0), new Ichigo());
        Debug.Log(field.ToString());
        field.RowAttack(0);
    }

    // Update is called once per frame
    void Update()
    {
        //
    }

    public void PrintField()
    {
        Debug.Log(field.ToString());
    }
}
