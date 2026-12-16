using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SliderUIscript : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private PokemonScript pokemon;
    private float updatedValue;
    private float damageDownTime = 3;

    public void Update()
    {
        updatedValue = pokemon.Health;
        if ( slider.value != updatedValue)
        {
            slider.value = Mathf.Lerp(slider.value, updatedValue, damageDownTime * Time.deltaTime);
        }
    }

    
}
