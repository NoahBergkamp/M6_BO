using UnityEngine;
using UnityEngine.UI;

public class hpHandler : MonoBehaviour
{
    private float Maxhealth = 100f;
    [SerializeField] private float Health;
    private Slider HealthSlider;
    [SerializeField] private Graphic FillImage;
    [SerializeField] private PokemonScript pokemon;

    void Start()
    {
        HealthSlider = GetComponent<Slider>();

        Debug.Log("recieved health" + Maxhealth);
        Maxhealth = pokemon.Health;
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