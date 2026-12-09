using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class AttacksManager : MonoBehaviour
{
    [SerializeField] private Pokemon enemy, player;
    [SerializeField] PokemonScript enemyScript, playerScript;

    private void Start()
    {
        CalculateSpeed();
    }
    public void CalculateSpeed()
    {
        if (player.speed < enemy.speed)
        {
            enemyScript.Attack();
            playerScript.Attack();
        }
        else if (player.speed > enemy.speed)
        {
            playerScript.Attack();
            enemyScript.Attack();

        }
        else
        {
            int attackOrder = UnityEngine.Random.Range(0, 1);
            if (attackOrder == 0)
            {
                enemyScript.Attack();
                playerScript.Attack();
            }
            else
            {
                playerScript.Attack();
                enemyScript.Attack();
            }
        }
    }
}
    