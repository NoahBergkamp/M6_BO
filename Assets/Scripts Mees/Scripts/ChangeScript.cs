using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScript : MonoBehaviour
{
    FadeInOut fade;
    void Start()
    {
        fade = FindAnyObjectByType<FadeInOut>();
    }
    private void Update()
    {
        Die();
    }
    public IEnumerator ChangeScene()
    {
        fade.FadeIn();
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene("DeathScene");
    }
    public void Die()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            StartCoroutine(ChangeScene());
        }
    }
}
