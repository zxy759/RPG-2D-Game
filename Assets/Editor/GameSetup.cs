using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 一键接入：音效管理器 + 波次系统 + 通关面板
public static class GameSetup
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const string AudioDir = "Assets/Audio";
    const string FontPath = "Assets/Fonts/GameFont.ttf";

    [MenuItem("工具/⑥ 接入音效 + 波次 + 通关面板")]
    public static void MenuEntry()
    {
        Build();
        EditorUtility.DisplayDialog("完成",
            "已接入：\n" +
            "① AudioManager（5 个音效已自动分配）\n" +
            "② WaveManager（3 波 × 3 只）\n" +
            "③ 通关面板（GameUI 下）\n\n" +
            "打开 Unity 按 Play 就能听到声音、打完三波会弹通关。", "好");
    }

    public static void Batch() => Build();

    static void Build()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        var font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);

        // ---------- 1. AudioManager ----------
        var audioGo = GameObject.Find("Audio");
        if (audioGo == null) audioGo = new GameObject("Audio");
        var am = audioGo.GetComponent<AudioManager>();
        if (am == null) am = audioGo.AddComponent<AudioManager>();

        am.attackClip = LoadClip("slash.wav");
        am.hitClip = LoadClip("hit.wav");
        am.enemyDieClip = LoadClip("enemy_die.wav");
        am.playerHurtClip = LoadClip("player_hurt.wav");
        am.waveClearClip = LoadClip("wave_clear.wav");
        EditorUtility.SetDirty(am);
        Debug.Log("[GameSetup] AudioManager 已配置");

        // ---------- 2. WaveManager ----------
        var spawner = Object.FindObjectOfType<EnemySpawner>();
        if (spawner == null) Debug.LogError("[GameSetup] 场景里没有 EnemySpawner，请先跑「工具/④」");

        var waveGo = GameObject.Find("WaveManager");
        if (waveGo == null) waveGo = new GameObject("WaveManager");
        var wm = waveGo.GetComponent<WaveManager>();
        if (wm == null) wm = waveGo.AddComponent<WaveManager>();
        wm.spawner = spawner;
        wm.waveCount = 3;
        wm.enemiesPerWave = 3;
        EditorUtility.SetDirty(wm);

        // ---------- 3. 通关面板 ----------
        var canvas = GameObject.Find("GameUI");
        if (canvas == null)
        {
            Debug.LogError("[GameSetup] 找不到 GameUI，请先跑「工具/⑤」");
        }
        else
        {
            var old = canvas.transform.Find("VictoryPanel");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var panel = CreatePanel("VictoryPanel", canvas.transform, new Color(0f, 0.18f, 0.08f, 0.88f));
            CreateText(panel, "通 关 ！", 96, new Vector2(0, 200), new Vector2(900, 140), font);
            CreateText(panel, "你清空了所有波次的敌人", 34, new Vector2(0, 90), new Vector2(1000, 60), font);
            var bRestart = CreateButton(panel, "重新开始", new Vector2(0, -30), new Vector2(380, 76), font);
            var bMenu = CreateButton(panel, "返回主菜单", new Vector2(0, -130), new Vector2(380, 76), font);

            var vui = canvas.GetComponent<VictoryUI>();
            if (vui == null) vui = canvas.AddComponent<VictoryUI>();
            vui.panel = panel.gameObject;
            vui.restartButton = bRestart;
            vui.menuButton = bMenu;
            vui.mainMenuScene = "MainMenu";
            EditorUtility.SetDirty(vui);

            wm.victoryUI = vui;
            panel.gameObject.SetActive(false);
            Debug.Log("[GameSetup] 通关面板已生成");
        }

        if (Object.FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("[GameSetup] 全部完成");
    }

    static AudioClip LoadClip(string file)
    {
        string path = AudioDir + "/" + file;
        var c = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        if (c == null) Debug.LogWarning("[GameSetup] 找不到音频: " + path);
        return c;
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

        go.GetComponent<Image>().color = new Color(0.18f, 0.22f, 0.30f, 1f);
        CreateText(go.transform, label, 34, Vector2.zero, size, font);
        return go.GetComponent<Button>();
    }
}
