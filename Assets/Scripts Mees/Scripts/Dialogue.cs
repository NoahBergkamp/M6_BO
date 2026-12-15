using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class Dialogue : MonoBehaviour
{
    //UI References
    [SerializeField] private GameObject Canvas;
    [SerializeField] private TMP_Text dialogueText;

    //Dialogue content
    [SerializeField][TextArea] private string[] dialogueWords;
    private int step;

    private void Start()
    {
        StartCoroutine(ShowDialogue());
    }

    public IEnumerator ShowDialogue()
    {
        yield return new WaitForSeconds(1);
        Canvas.SetActive(true);
        dialogueText.text = dialogueWords[step];
        step = 1;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (step >= dialogueWords.Length)
            {
                Restart();
            }
            else
            {
                Canvas.SetActive(true);
                dialogueText.text = dialogueWords[step];
                step += 1;
            }
        }
    }
    public void Restart()
    {
        SceneManager.LoadScene("NoahScene");
    }
}
