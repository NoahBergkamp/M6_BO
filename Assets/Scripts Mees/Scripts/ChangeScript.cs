using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScript : MonoBehaviour
{
    FadeInOut fade;
    HpHandler hpHandler;
   
    
    void Start()
    {
        fade = FindAnyObjectByType<FadeInOut>();
        hpHandler = FindAnyObjectByType<HpHandler>();
    }
    private void Update()
    {
        if (hpHandler.Health <= 0)
        {
            Die();
        }
    }
    public IEnumerator ChangeScene()
    {
        fade.FadeIn();
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene("DeathScene");
    }
    public void Die()
    {
        StartCoroutine(ChangeScene());
    }
}
