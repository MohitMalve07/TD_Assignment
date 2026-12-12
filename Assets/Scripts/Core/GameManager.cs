using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public bool gameEnded;
    public bool isVictory;

    void Awake()
    {
        instance = this;
        gameEnded = false;
        isVictory = false;
        Time.timeScale = 1f;
    }

    public void GameOver()
    {
        if (gameEnded)
        {
            return;
        }

        gameEnded = true;
        isVictory = false;
        Debug.Log("Game Over");
    }

    public void Victory()
    {
        if (gameEnded)
        {
            return;
        }

        gameEnded = true;
        isVictory = true;
        Debug.Log("Victory");
    }

    public void SetPaused(bool paused)
    {
        Time.timeScale = paused ? 0f : 1f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
