
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "MINIGAME";
    [SerializeField] private string creditsText = "Team Credits";

    private UIDocument uiDocument;
    private VisualElement root;

    void Awake()
    {
        uiDocument = GetComponent<UIDocument>();
        root = uiDocument.rootVisualElement;

        Button startButton = root.Q<Button>("start-button");
        Button creditsButton = root.Q<Button>("credit_button");
        Button quitButton = root.Q<Button>("quit-button");

        if (startButton != null)
            startButton.clicked += StartGame;

        if (creditsButton != null)
            creditsButton.clicked += ShowCredits;

        if (quitButton != null)
            quitButton.clicked += QuitGame;
    }

    private void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    private void ShowCredits()
    {
        VisualElement creditsPanel = new VisualElement();

        creditsPanel.style.position = Position.Absolute;
        creditsPanel.style.left = 0;
        creditsPanel.style.top = 0;
        creditsPanel.style.width = Length.Percent(100);
        creditsPanel.style.height = Length.Percent(100);
        creditsPanel.style.backgroundColor = new Color(0, 0, 0, 0.9f);
        creditsPanel.style.justifyContent = Justify.Center;
        creditsPanel.style.alignItems = Align.Center;

        Label namesLabel = new Label(creditsText);
        namesLabel.style.color = Color.white;
        namesLabel.style.fontSize = 24;
        namesLabel.style.unityTextAlign = TextAnchor.MiddleCenter;

        Button backButton = new Button();
        backButton.text = "BACK";
        backButton.clicked += () => root.Remove(creditsPanel);

        creditsPanel.Add(namesLabel);
        creditsPanel.Add(backButton);

        root.Add(creditsPanel);
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}
