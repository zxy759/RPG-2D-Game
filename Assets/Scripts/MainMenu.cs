using UnityEngine;
using UnityEngine.SceneManagement;

// 主菜单：开始游戏 / 退出
public class MainMenu : MonoBehaviour
{
    public string gameScene = "SampleScene";

    public void StartGame()
    {
        SceneManager.LoadScene(gameScene);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
