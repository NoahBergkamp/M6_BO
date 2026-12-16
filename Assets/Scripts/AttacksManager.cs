using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class AttacksManager : MonoBehaviour
{
    [SerializeField] private Pokemon enemy, player;
    [SerializeField] PokemonScript enemyScript, playerScript;
    [SerializeField] private GameObject ButtonUI;
    private int enemyAttackChoice;

    public IEnumerator CalculateSpeed(int attackChoiceMade)
    {
        ButtonUI.SetActive(false);
        Debug.Log("calculating speed");
        enemyAttackChoice = UnityEngine.Random.Range(0, 1);
        int playerAttackChoice = attackChoiceMade;
        if (player.speed < enemy.speed)
        {
            enemyScript.Attack(enemyAttackChoice);
            yield return new WaitForSeconds(3);
            playerScript.Attack(playerAttackChoice);
            yield return new WaitForSeconds(3);
            ButtonUI.SetActive(true);

        }
        else if (player.speed > enemy.speed)
        {
            playerScript.Attack(playerAttackChoice);
            yield return new WaitForSeconds(2);
            enemyScript.Attack(enemyAttackChoice);
            yield return new WaitForSeconds(3);
            ButtonUI.SetActive(true);
        }
        else
        {
            int attackOrder = UnityEngine.Random.Range(0, 1);
            if (attackOrder == 0)
            {
                enemyScript.Attack(enemyAttackChoice);
                yield return new WaitForSeconds(3);
                playerScript.Attack(playerAttackChoice);
                yield return new WaitForSeconds(3);
                ButtonUI.SetActive(true);
            }
            else
            {
                playerScript.Attack(playerAttackChoice);
                yield return new WaitForSeconds(3);
                enemyScript.Attack(enemyAttackChoice);
                yield return new WaitForSeconds(3);
                ButtonUI.SetActive(true);
            }
        }
    }
}
    