using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    Team alliedTeam;
    Team enemyTeam;
    Field field = new Field();

    // Start is called before the first frame update
    void Start()
    {
        alliedTeam = CardData.currentTeam;
        enemyTeam = CardData.currentEnemyTeam;
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                field.AddCard( new Vector2Int(i, j), enemyTeam.totalCards[i, j]);
                field.AddCard( new Vector2Int(i + 2, j), alliedTeam.totalCards[i, j]);
            }
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
