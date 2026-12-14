using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("Referencias de UI")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Text playButtonLabel;
    [SerializeField] private Text quitButtonLabel;
    [SerializeField] private Text blinkPromptText;

    private int selectedIndex = 0;
    private float blinkTimer = 0f;
    private Font retroFont;

    void Start()
    {
        ApplyRetroFontToAllTexts();

        if (playButton != null)
        {
            playButton.onClick.RemoveAllListeners();
            playButton.onClick.AddListener(PlayGame);
        }

        if (quitButton != null)
        {
            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(QuitGame);
        }

        UpdateSelectionVisuals();
    }

    void Update()
    {
        HandleKeyboardNavigation();
        AnimateBlinkPrompt();
    }

    private void HandleKeyboardNavigation()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            selectedIndex = 1 - selectedIndex;
            UpdateSelectionVisuals();
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
        {
            if (selectedIndex == 0)
                PlayGame();
            else
                QuitGame();
        }
    }

    private void AnimateBlinkPrompt()
    {
        if (blinkPromptText == null) return;
        blinkTimer += Time.unscaledDeltaTime;
        blinkPromptText.enabled = Mathf.FloorToInt(blinkTimer * 2f) % 2 == 0;
    }

    private void UpdateSelectionVisuals()
    {
        if (playButtonLabel != null)
            playButtonLabel.text = (selectedIndex == 0 ? "> " : "  ") + "JUGAR";

        if (quitButtonLabel != null)
            quitButtonLabel.text = (selectedIndex == 1 ? "> " : "  ") + "SALIR";
    }

    private void ApplyRetroFontToAllTexts()
    {
        retroFont = Font.CreateDynamicFontFromOSFont(new[] { "Consolas", "Courier New", "Lucida Console" }, 28);
        if (retroFont == null) return;

        foreach (Text txt in FindObjectsByType<Text>(FindObjectsSortMode.None))
        {
            txt.font = retroFont;
        }
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("level01");
    }

    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}
