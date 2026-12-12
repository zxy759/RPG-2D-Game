using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;

// 把 HealthUI 挂到 Hp 物体上并连好引用，然后重新打包
public static class HealthUISetup
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";

    [MenuItem("工具/⑨ 接入血条 UI 事件并重新打包")]
    public static void MenuEntry()
    {
        Assign();
        var rep = Builder.Build();
        EditorUtility.DisplayDialog("完成", $"血条 UI 已改为事件订阅，打包：{rep.summary.result}", "好");
    }

    public static void Batch()
    {
        Assign();
        var rep = Builder.Build();
        Debug.Log("[HealthUISetup] 打包结果: " + rep.summary.result);
        EditorApplication.Exit(rep.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
    }

    static void Assign()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        var playerHealth = Object.FindObjectOfType<PlayerHealth>();
        if (playerHealth == null) { Debug.LogError("[HealthUISetup] 找不到 PlayerHealth"); return; }

        // 找到 Hp 文本物体
        var hp = GameObject.Find("Hp");
        if (hp == null) { Debug.LogError("[HealthUISetup] 找不到名为 Hp 的物体"); return; }

        var text = hp.GetComponent<TMP_Text>();
        var anim = hp.GetComponent<Animator>();

        var ui = hp.GetComponent<HealthUI>();
        if (ui == null) ui = hp.AddComponent<HealthUI>();

        ui.player = playerHealth;
        ui.healthText = text;
        ui.healthTextAnim = anim;
        EditorUtility.SetDirty(ui);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        Debug.Log($"[HealthUISetup] 已挂 HealthUI 到 {hp.name}：player={playerHealth.name}, text={(text != null)}, anim={(anim != null)}");
    }
}
