using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// 一键打包 Windows 64 位版本
public static class Builder
{
    const string OutDir = "Build/RPG_Demo";
    const string ExeName = "RPG.exe";

    static readonly string[] Scenes =
    {
        "Assets/Scenes/MainMenu.unity",
        "Assets/Scenes/SampleScene.unity",
    };

    [MenuItem("工具/⑦ 打包 Windows 版（Build/RPG_Demo）")]
    public static void MenuEntry()
    {
        var report = Build();
        EditorUtility.DisplayDialog("打包完成",
            $"结果：{report.summary.result}\n" +
            $"大小：{report.summary.totalSize / 1024f / 1024f:F0} MB\n" +
            $"错误：{report.summary.totalErrors}\n\n输出目录：{OutDir}", "好");
    }

    // 命令行入口：-executeMethod Builder.Batch
    public static void Batch()
    {
        var report = Build();
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError($"[Builder] 打包失败：{report.summary.result}");
            EditorApplication.Exit(1);
        }
        else
        {
            Debug.Log($"[Builder] 打包成功，输出：{Path.GetFullPath(OutDir)}");
            EditorApplication.Exit(0);
        }
    }

    public static BuildReport Build()
    {
        // 画面设置：1280x720 窗口化，方便投影仪
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.productName = "像素冒险";
        PlayerSettings.companyName = "CourseWork";
        PlayerSettings.runInBackground = true;

        if (Directory.Exists(OutDir)) Directory.Delete(OutDir, true);
        Directory.CreateDirectory(OutDir);

        var options = new BuildPlayerOptions
        {
            scenes = Scenes,
            locationPathName = Path.Combine(OutDir, ExeName),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None,
        };

        Debug.Log("[Builder] 开始打包：" + options.locationPathName);
        var report = BuildPipeline.BuildPlayer(options);
        var s = report.summary;
        Debug.Log($"[Builder] 结果={s.result} 大小={s.totalSize / 1024f / 1024f:F1}MB 用时={s.totalTime} 错误={s.totalErrors} 警告={s.totalWarnings}");
        return report;
    }
}
