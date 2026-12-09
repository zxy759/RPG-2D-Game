using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 一键生成：暂停面板 + 死亡面板 + 主菜单场景，并把引用/按钮全部连好
public static class UISetup
{
    const string GameScenePath = "Assets/Scenes/SampleScene.unity";
    const string MenuScenePath = "Assets/Scenes/MainMenu.unity";

    [MenuItem("工具/⑤ 生成主菜单 + 暂停/死亡 UI")]
    public static void MenuEntry()
    {
        Build();
        EditorUtility.DisplayDialog("完成",
            "已生成：\n" +
            "① 游戏场景里的暂停面板（ESC）\n" +
            "② 死亡结算面板\n" +
            "③ MainMenu 主菜单场景\n" +
            "④ 已加入 Build Settings（主菜单为 0 号场景）", "好");
    }

    // 命令行入口：-executeMethod UISetup.Batch
    public static void Batch() => Build();

    static void Build()
    {
        var font = GetFont();

        // ========== 1. 游戏场景 ==========
        var scene = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);
        BuildInGameUI(font);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[UISetup] 游戏场景 UI 已生成");

        // ========== 2. 主菜单场景 ==========
        BuildMainMenuScene(font);
        Debug.Log("[UISetup] 主菜单场景已生成");

        // ========== 3. Build Settings ==========
        var list = new List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene(MenuScenePath, true),
            new EditorBuildSettingsScene(GameScenePath, true),
        };
        EditorBuildSettings.scenes = list.ToArray();
        Debug.Log("[UISetup] Build Settings 已更新（MainMenu=0, SampleScene=1）");
    }

    // ---------------- 游戏内 UI ----------------
    static void BuildInGameUI(Font font)
    {
        var old = GameObject.Find("GameUI");
        if (old != null) Object.DestroyImmediate(old);

        EnsureEventSystem();

        var canvas = CreateCanvas("GameUI", 100);

        // ---- 暂停面板 ----
        var pause = CreatePanel("PausePanel", canvas.transform, new Color(0f, 0f, 0f, 0.78f));
        CreateText(pause, "暂 停", 72, new Vector2(0, 200), new Vector2(700, 110), font);
        var bResume = CreateButton(pause, "继续游戏", new Vector2(0, 50), new Vector2(380, 76), font);
        var bRestart = CreateButton(pause, "重新开始", new Vector2(0, -50), new Vector2(380, 76), font);
        var bMenu = CreateButton(pause, "返回主菜单", new Vector2(0, -150), new Vector2(380, 76), font);
        pause.gameObject.SetActive(false);

        var pm = canvas.AddComponent<PauseMenu>();
        pm.panel = pause.gameObject;
        pm.resumeButton = bResume;
        pm.restartButton = bRestart;
        pm.menuButton = bMenu;
        pm.mainMenuScene = "MainMenu";

        // ---- 死亡面板 ----
        var over = CreatePanel("GameOverPanel", canvas.transform, new Color(0.22f, 0f, 0f, 0.85f));
        CreateText(over, "你 死 了", 96, new Vector2(0, 200), new Vector2(900, 140), font);
        CreateText(over, "按下方按钮重新开始", 32, new Vector2(0, 90), new Vector2(800, 60), font);
        var bRetry = CreateButton(over, "重新开始", new Vector2(0, -30), new Vector2(380, 76), font);
        var bBack = CreateButton(over, "返回主菜单", new Vector2(0, -130), new Vector2(380, 76), font);
        over.gameObject.SetActive(false);

        var go = canvas.AddComponent<GameOverUI>();
        go.player = Object.FindObjectOfType<PlayerHealth>();
        go.panel = over.gameObject;
        go.restartButton = bRetry;
        go.menuButton = bBack;
        go.mainMenuScene = "MainMenu";

        if (go.player == null) Debug.LogWarning("[UISetup] 场景里找不到 PlayerHealth，死亡面板不会触发");
    }

    // ---------------- 主菜单 ----------------
    static void BuildMainMenuScene(Font font)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        var cam = Object.FindObjectOfType<Camera>();
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.06f, 0.08f, 0.12f, 1f);
            cam.orthographic = true;
        }

        EnsureEventSystem();
        var canvas = CreateCanvas("MenuCanvas", 0);

        CreateText(canvas.transform, "像素冒险", 110, new Vector2(0, 240), new Vector2(1000, 160), font);
        CreateText(canvas.transform, "WASD 移动   J 攻击   ESC 暂停", 34,
            new Vector2(0, 110), new Vector2(1100, 60), font);

        var bStart = CreateButton(canvas.transform, "开始游戏", new Vector2(0, -40), new Vector2(420, 84), font);
        var bQuit = CreateButton(canvas.transform, "退出游戏", new Vector2(0, -160), new Vector2(420, 84), font);

        var mm = canvas.AddComponent<MainMenu>();
        mm.gameScene = "SampleScene";

        // 按钮事件需要在编辑器里持久化（运行时 AddListener 不会被保存）
        UnityEventTools.AddPersistentListener(bStart.onClick, mm.StartGame);
        UnityEventTools.AddPersistentListener(bQuit.onClick, mm.QuitGame);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, MenuScenePath);
    }

    // ---------------- 工具方法 ----------------
    const string FontDir = "Assets/Fonts";
    const string FontPath = "Assets/Fonts/GameFont.ttf";

    static Font GetFont()
    {
        // 必须用"项目里的字体资源"，不能用 Font.CreateDynamicFontFromOSFont：
        // 后者是运行时对象，存不进场景（m_Font 会变成 fileID: 0，文字全消失）
        if (!AssetDatabase.IsValidFolder(FontDir))
        {
            AssetDatabase.CreateFolder("Assets", "Fonts");
            AssetDatabase.Refresh();
        }

        string abs = System.IO.Path.Combine(Directory.GetCurrentDirectory(), FontPath);
        if (!System.IO.File.Exists(abs))
        {
            string src = @"C:\Windows\Fonts\simhei.ttf";
            if (System.IO.File.Exists(src))
            {
                System.IO.File.Copy(src, abs);
                AssetDatabase.ImportAsset(FontPath, ImportAssetOptions.ForceSynchronousImport);
                Debug.Log("[UISetup] 已导入字体 Assets/Fonts/GameFont.ttf");
            }
            else Debug.LogError("[UISetup] 系统里没有 simhei.ttf，请手动放一个中文字体到 " + FontPath);
        }

        var f = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (f == null) Debug.LogError("[UISetup] 字体加载失败：" + FontPath);
        return f;
    }

    static void EnsureEventSystem()
    {
        if (Object.FindObjectOfType<EventSystem>() != null) return;
        var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        Debug.Log("[UISetup] 创建了 EventSystem");
    }

    static GameObject CreateCanvas(string name, int order)
    {
        var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var c = go.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = order;

        var s = go.GetComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1920, 1080);
        s.matchWidthOrHeight = 0.5f;
        return go;
    }

    static RectTransform CreatePanel(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        go.GetComponent<Image>().color = color;
        return rt;
    }

    static Text CreateText(Transform parent, string content, int size, Vector2 pos, Vector2 box, Font font)
    {
        var go = new GameObject("Text", typeof(Text));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = box;
        rt.anchoredPosition = pos;

        var t = go.GetComponent<Text>();
        t.text = content;
        t.font = font;
        t.fontSize = size;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    static Button CreateButton(Transform parent, string label, Vector2 pos, Vector2 size, Font font)
    {
        var go = new GameObject("Button_" + label, typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;

        var img = go.GetComponent<Image>();
        img.color = new Color(0.18f, 0.22f, 0.30f, 1f);

        CreateText(go.transform, label, 34, Vector2.zero, size, font);
        return go.GetComponent<Button>();
    }
}
