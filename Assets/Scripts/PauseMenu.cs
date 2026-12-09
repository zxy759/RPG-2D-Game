using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// ESC 呼出暂停面板：继续 / 重开 / 回主菜单
public class PauseMenu : MonoBehaviour
{
    [Header("引用")]
    public GameObject panel;
    public Button resumeButton;
    public Button restartButton;
    public Button menuButton;

    [Header("场景名")]
    public string mainMenuScene = "MainMenu";

    bool paused;

    void Awake()
    {
        if (panel != null) panel.SetActive(false);
        if (resumeButton != null) resumeButton.onClick.AddListener(Resume);
        if (restartButton != null) restartButton.onClick.AddListener(Restart);
        if (menuButton != null) menuButton.onClick.AddListener(ToMenu);
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (paused) Resume();
        else Pause();
    }

    void Pause()
    {
        paused = true;
        if (panel != null) panel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        paused = false;
        if (panel != null) panel.SetActive(false);
        Time.timeScale = 1f;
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
