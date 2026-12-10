using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats instance;

    public int startCoins = 200;
    public int startLives = 10;

    public int coins;
    public int lives;
    public int wavesSurvived;
    public int enemiesDefeated;
    public int coinsEarned;

    void Awake()
    {
        instance = this;
        coins = startCoins;
        lives = startLives;
        wavesSurvived = 0;
        enemiesDefeated = 0;
        coinsEarned = 0;
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        coinsEarned += amount;
    }

    public bool SpendCoins(int amount)
    {
        if (coins < amount)
        {
            return false;
        }

        coins -= amount;
        return true;
    }

    public void TakeDamage(int amount)
    {
        lives = Mathf.Max(0, lives - amount);

        if (lives <= 0 && GameManager.instance != null)
        {
            GameManager.instance.GameOver();
        }
    }
}
