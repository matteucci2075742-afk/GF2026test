
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class FinalScreenController : MonoBehaviour
{
    private UIDocument uiDocument;

    void Awake()
    {
        uiDocument = GetComponent<UIDocument>();

        VisualElement root = uiDocument.rootVisualElement;

        Button resumeButton = root.Q<Button>("resume-button");

        if (resumeButton != null)
        {
            resumeButton.clicked += RestartGame;
        }
    }

    private void RestartGame()
    {
        SceneManager.LoadScene("MINIGAME");
    }
}
