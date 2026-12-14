using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static int LastLevelIndex { get; private set; } = 1;
    public static int LastBlocksLeft { get; private set; } = 0;
    public static bool IsVictory { get; private set; } = false;

    int blocksLeft;

    void Start()
    {
        blocksLeft = GameObject.FindGameObjectsWithTag("Block").Length;
        LastLevelIndex = SceneManager.GetActiveScene().buildIndex;
        LastBlocksLeft = blocksLeft;
        IsVictory = true;
        Debug.Log("Bloques iniciales: " + blocksLeft);
    }

    public void DecreaseBlock()
    {
        blocksLeft -= 1;
        LastBlocksLeft = Mathf.Max(0, blocksLeft);
        Debug.Log("Quedan: " + blocksLeft + " bloques en el juego");

        if (blocksLeft <= 0)
        {
            Debug.Log("Nivel completado");
            NextScene();
        }
    }

    public void NextScene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;
      
        if (nextIndex < SceneManager.sceneCountInBuildSettings - 1)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            IsVictory = true;
            LastLevelIndex = 1;
            LastBlocksLeft = 0;
            SceneManager.LoadScene("GameOver");
        }
    }

    public void GameOver()
    {
        LastLevelIndex = SceneManager.GetActiveScene().buildIndex;
        LastBlocksLeft = Mathf.Max(0, blocksLeft);
        IsVictory = true;
        SceneManager.LoadScene("GameOver");
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
