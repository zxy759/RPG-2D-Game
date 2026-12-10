using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 通关面板：由 WaveManager 调用 Show()
public class VictoryUI : MonoBehaviour
{
    public GameObject panel;
    public Button restartButton;
    public Button menuButton;
    public string mainMenuScene = "MainMenu";

    void Awake()
    {
        if (panel != null) panel.SetActive(false);
        if (restartButton != null) restartButton.onClick.AddListener(Restart);
        if (menuButton != null) menuButton.onClick.AddListener(ToMenu);
    }

    public void Show()
    {
        if (panel != null) panel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }
}
