using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsUI : MonoBehaviour
{
    public string mainMenuSceneName = "MainMenu";

    public void Back()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
