using UnityEngine;

public class StartFade : MonoBehaviour
{
    FadeInOut fade;
    void Start()
    {
        fade = FindAnyObjectByType<FadeInOut>();
        fade.FadeOut();
    }
}
