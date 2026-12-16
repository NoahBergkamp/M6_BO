using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HpHandler : MonoBehaviour
{
    private float Maxhealth = 100f;
    [SerializeField] private float health;
    public float Health
    {
        get { return health; }
        set
        {
            health = Mathf.Clamp(value, 0, Maxhealth);
            HealthSlider.value = health;
        }
    }
    private Slider HealthSlider;
    [SerializeField] private Graphic FillImage;
    [SerializeField] private PokemonScript pokemonScript;
    [SerializeField] private Pokemon pokemon;

    private
    void Start()
    {
        HealthSlider = GetComponent<Slider>();
        Maxhealth = pokemon.health;
        Debug.Log("recieved health " + Maxhealth);
        HealthSlider.maxValue = Maxhealth;
    }

    void Update()
    {
        
        if (HealthSlider.value <= 25 * Maxhealth/100)
        {
            Debug.Log("damage shown");
            FillImage.color = Color.red;
        }
        else if (HealthSlider.value <= 50 * Maxhealth / 100)
        {
            FillImage.color = Color.yellow;
        }
        else
        {
            FillImage.color = Color.green;
        }

        if (Input.GetKey(KeyCode.Space))
        {
            Health -= 5f;
        }
    }
    private Image CreateFill()
    {
        var areaGO = new GameObject("Fill Area", typeof(RectTransform));
        var area = areaGO.GetComponent<RectTransform>();
        area.SetParent(HealthSlider.transform, false);
        area.anchorMin = Vector2.zero;
        area.anchorMax = Vector2.one;
        area.offsetMin = Vector2.zero;
        area.offsetMax = Vector2.zero;

        var fillGO = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        var rt = fillGO.GetComponent<RectTransform>();
        rt.SetParent(area, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        HealthSlider.fillRect = rt;
        return fillGO.GetComponent<Image>();
    }
}