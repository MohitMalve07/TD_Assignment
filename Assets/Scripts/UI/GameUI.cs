using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    public Text hpText;
    public Text coinsText;
    public Text waveText;
    public GameObject pauseMenu;

    private int lastLives = -1;
    private int lastCoins = -1;
    private int lastWave = -1;

    void Update()
    {
        if (PlayerStats.instance == null)
        {
            return;
        }

        if (hpText != null && PlayerStats.instance.lives != lastLives)
        {
            lastLives = PlayerStats.instance.lives;
            hpText.text = $"HP: {lastLives} / {PlayerStats.instance.startLives}";
        }

        if (coinsText != null && PlayerStats.instance.coins != lastCoins)
        {
            lastCoins = PlayerStats.instance.coins;
            coinsText.text = lastCoins.ToString();
        }

        if (waveText != null && PlayerStats.instance.wavesSurvived != lastWave)
        {
            lastWave = PlayerStats.instance.wavesSurvived;
            int totalWaves = WaveSpawner.instance != null ? WaveSpawner.instance.TotalWaves : 0;
            waveText.text = totalWaves > 0
                ? $"WAVE: {lastWave} / {totalWaves}"
                : $"WAVE: {lastWave}";
        }
    }

    public void Pause()
    {
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(true);
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.SetPaused(true);
        }
    }

    public void Resume()
    {
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.SetPaused(false);
        }
    }

    public void Restart()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.Restart();
        }
    }

    public void Exit()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.SetPaused(false);
        }

        Application.Quit();
    }

    public void SelectTower(TowerDataSO tower)
    {
        if (BuildManager.instance != null && tower != null)
        {
            BuildManager.instance.SelectTower(tower);
        }
    }
}
