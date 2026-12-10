using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 把背景音乐接到 AudioManager，并顺带重新打包
public static class BgmSetup
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const string BgmPath = "Assets/Audio/679054_migfus20_relaxing-chiptune-music.mp3";

    [MenuItem("工具/⑧ 接入背景音乐并重新打包")]
    public static void MenuEntry()
    {
        Assign();
        var rep = Builder.Build();
        EditorUtility.DisplayDialog("完成",
            $"BGM 已接入，打包结果：{rep.summary.result}", "好");
    }

    public static void Batch()
    {
        Assign();
        var rep = Builder.Build();
        Debug.Log("[BgmSetup] 打包结果: " + rep.summary.result);
        EditorApplication.Exit(rep.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
    }

    static void Assign()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var am = Object.FindObjectOfType<AudioManager>();
        if (am == null) { Debug.LogError("[BgmSetup] 场景里没有 AudioManager"); return; }

        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(BgmPath);
        if (clip == null) { Debug.LogError("[BgmSetup] 找不到音频：" + BgmPath); return; }

        am.bgmClip = clip;
        am.bgmVolume = 0.3f;
        EditorUtility.SetDirty(am);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log($"[BgmSetup] 已接入 BGM：{clip.name}，时长 {clip.length:F1}s，音量 0.3");
    }
}
