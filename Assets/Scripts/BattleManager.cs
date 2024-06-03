using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    Team alliedTeam;
    Team enemyTeam;
    Field field = new Field();
    public CombatSlot[] rowOne = new CombatSlot[3];
    public CombatSlot[] rowTwo = new CombatSlot[3];
    public CombatSlot[] rowThree = new CombatSlot[3];
    public CombatSlot[] rowFour = new CombatSlot[3];
    public CombatSlot[,] slotField = new CombatSlot[4, 3];


    // Start is called before the first frame update
    void Start()
    {
        setField();
        setSlotField();
        field.RowAttack(0);
    }

    //Jankey solution to unity not allowing 2d arrys to be displayed in the editor
    private void setSlotField()
    {
        for (int i = 0; i < rowOne.Length; i++)
        {
            slotField[0, i] = rowOne[i];
            slotField[1, i] = rowTwo[i];
            slotField[2, i] = rowThree[i];
            slotField[3, i] = rowFour[i];
        }
        
        field.slotField = slotField;
    }

    public void setField()
    {
        alliedTeam = CardData.currentTeam;
        enemyTeam = CardData.currentEnemyTeam;
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if(enemyTeam != null && enemyTeam.totalCards[i, j] != null )
                {
                    field.AddCard( new Vector2Int(i, j), enemyTeam.totalCards[i, j]);
                }
                if(alliedTeam != null && alliedTeam.totalCards[i, j] != null)
                {
                    field.AddCard( new Vector2Int(i + 2, j), alliedTeam.totalCards[i, j]);
                }
            }
        }
        Debug.Log(field);
        for (int i = 0; i < rowOne.Length; i++)
        {
            rowOne[i].spawnCard(field.GetCard(new Vector2Int(0, i)));
            rowTwo[i].spawnCard(field.GetCard(new Vector2Int(1, i)));
            rowThree[i].spawnCard(field.GetCard(new Vector2Int(2, i)));
            rowFour[i].spawnCard(field.GetCard(new Vector2Int(3, i)));
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
