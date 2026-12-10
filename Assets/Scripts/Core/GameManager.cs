using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public bool gameEnded;

    void Awake()
    {
        instance = this;
        gameEnded = false;
        Time.timeScale = 1f;
    }

    public void GameOver()
    {
        if (gameEnded)
        {
            return;
        }

        gameEnded = true;
        Debug.Log("Game Over");
    }

    public void Victory()
    {
        if (gameEnded)
        {
            return;
        }

        gameEnded = true;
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
