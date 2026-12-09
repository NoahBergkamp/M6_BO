using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class AttacksManager : MonoBehaviour
{
    [SerializeField] private Pokemon enemy, player;
    [SerializeField] PokemonScript enemyScript, playerScript;
    private int enemyAttackChoice;

    public void CalculateSpeed(int attackChoiceMade)
    {
        Debug.Log("calculating speed");
        enemyAttackChoice = UnityEngine.Random.Range(0, 1);
        int playerAttackChoice = attackChoiceMade;
        if (player.speed < enemy.speed)
        {
            enemyScript.Attack(enemyAttackChoice);
            playerScript.Attack(playerAttackChoice);
        }
        else if (player.speed > enemy.speed)
        {
            playerScript.Attack(playerAttackChoice);
            enemyScript.Attack(enemyAttackChoice);

        }
        else
        {
            int attackOrder = UnityEngine.Random.Range(0, 1);
            if (attackOrder == 0)
            {
                enemyScript.Attack(enemyAttackChoice);
                playerScript.Attack(playerAttackChoice);
            }
            else
            {
                playerScript.Attack(playerAttackChoice);
                enemyScript.Attack(enemyAttackChoice);
            }
        }
    }
}
    