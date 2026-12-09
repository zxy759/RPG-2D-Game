using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 玩家死亡时弹出结算面板，并可重开 / 回主菜单
public class GameOverUI : MonoBehaviour
{
    [Header("引用")]
    public PlayerHealth player;
    public GameObject panel;
    public Button restartButton;
    public Button menuButton;

    [Header("场景名")]
    public string mainMenuScene = "MainMenu";

    void Awake()
    {
        if (panel != null) panel.SetActive(false);
        if (restartButton != null) restartButton.onClick.AddListener(Restart);
        if (menuButton != null) menuButton.onClick.AddListener(ToMenu);
    }

    void OnEnable()
    {
        if (player != null) player.OnDied += Show;
    }

    void OnDisable()
    {
        if (player != null) player.OnDied -= Show;
    }

    void Show()
    {
        if (panel != null) panel.SetActive(true);
        Time.timeScale = 0f;    // 暂停游戏，但 UI 按钮仍然可点（uGUI 用非缩放时间）
    }

    public void Restart()
    {
        Time.timeScale = 1f;    // 重开前一定要恢复时间，否则新场景是静止的
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }
}
