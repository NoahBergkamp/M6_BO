using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PokemonScript : MonoBehaviour
{
    [Header("Pokemon Stats")]
    public Pokemon stats;

    [Header("Attack Settings")]
    [SerializeField] private Attacks[] attackChoices;
    [SerializeField] private Attacks attackStat;
    private int attackIndex;
    public Slider healthSlider;

    [Header("Enemy Stats")]
    [SerializeField] PokemonScript enemyStat;

    [Header("References")]
    public DamageCalculation calculate;
    private float health;
    public float Health
    {
        get { return health; }
    }
    private float finalDamage;

    private void Awake()
    {
        health = stats.health;
        Debug.Log("private health: " + health);
        Debug.Log("public health: "+ Health);
    }
    public void Attack( int attackIndex)
    {
        Debug.Log("dealing damage");
        attackStat = attackChoices[attackIndex];
        finalDamage = calculate.Damage(
            stats.lvl,
            enemyStat.stats.defense,
            stats.attack,
            attackStat.power,
            attackStat.attackType,
            enemyStat.stats.type1,
            enemyStat.stats.type2);
        health -= finalDamage;
        healthSlider.value = health;
        Debug.Log("damage dealt");
    }
}
