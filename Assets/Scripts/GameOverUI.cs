using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [Header("Referencias de UI")]
    [SerializeField] private Text titleText;
    [SerializeField] private Text titleShadowText;
    [SerializeField] private Text statsText;
    [SerializeField] private Text subPromptText;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private Text retryButtonLabel;
    [SerializeField] private Text menuButtonLabel;

    private int selectedIndex = 0;
    private float blinkTimer = 0f;
    private Font retroFont;

    void Start()
    {
        ApplyRetroFontToAllTexts();
        PopulateStatusText();

        if (retryButton != null)
        {
            retryButton.onClick.RemoveAllListeners();
            retryButton.onClick.AddListener(RetryLevel);
        }

        if (menuButton != null)
        {
            menuButton.onClick.RemoveAllListeners();
            menuButton.onClick.AddListener(GoToMainMenu);
        }

        UpdateSelectionVisuals();
    }

    void Update()
    {
        HandleKeyboardNavigation();
        AnimateSubPrompt();
    }

    private void PopulateStatusText()
    {
        bool won = GameManager.IsVictory;
        string header = won ? "YOU WIN!" : "GAME OVER";

        if (titleText != null) titleText.text = header;
        if (titleShadowText != null) titleShadowText.text = header;

        if (statsText != null)
        {
            if (won)
            {
                statsText.text =
                    "NIVELES COMPLETADOS: 03 / 03\n" +
                    "ESTADO: MAQUINITA SUPERADA\n" +
                    "CLASIFICACION: S-RANK";
            }
            else
            {
                int levelNumber = Mathf.Clamp(GameManager.LastLevelIndex, 1, 3);
                statsText.text =
                    $"NIVEL ALCANZADO: 0{levelNumber}\n" +
                    $"BLOQUES RESTANTES: {GameManager.LastBlocksLeft:00}\n" +
                    "INSERT COIN TO CONTINUE";
            }
        }

        if (subPromptText != null)
        {
            subPromptText.text = won ? "- STAGE CLEAR! -" : "- TRY AGAIN! -";
        }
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
                RetryLevel();
            else
                GoToMainMenu();
        }
    }

    private void AnimateSubPrompt()
    {
        if (subPromptText == null) return;
        blinkTimer += Time.unscaledDeltaTime;
        subPromptText.enabled = Mathf.FloorToInt(blinkTimer * 2f) % 2 == 0;
    }

    private void UpdateSelectionVisuals()
    {
        string firstAction = GameManager.IsVictory ? "JUGAR DE NUEVO" : "REINTENTAR";

        if (retryButtonLabel != null)
            retryButtonLabel.text = (selectedIndex == 0 ? "> " : "  ") + firstAction;

        if (menuButtonLabel != null)
            menuButtonLabel.text = (selectedIndex == 1 ? "> " : "  ") + "MENU";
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

    public void RetryLevel()
    {
        int targetIndex = GameManager.IsVictory ? 1 : Mathf.Clamp(GameManager.LastLevelIndex, 1, 3);
        SceneManager.LoadScene(targetIndex);
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
