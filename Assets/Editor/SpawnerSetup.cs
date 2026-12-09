using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 自动把「刷怪点 + Spawner」配进场景：生成怪物预制体、建刷新点、挂脚本、连引用
public static class SpawnerSetup
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const string PrefabDir = "Assets/Prefabs";
    const string PrefabPath = "Assets/Prefabs/Enemy.prefab";

    // 刷新点位置（世界坐标），可按需改
    static readonly Vector2[] SpawnPositions =
    {
        new Vector2(6f, 1f),
        new Vector2(-6f, 1f),
        new Vector2(1f, -5f),
    };

    [MenuItem("工具/④ 一键配置刷怪点")]
    public static void MenuEntry()
    {
        Run();
        EditorUtility.DisplayDialog("完成", "已生成怪物预制体和 3 个刷新点，并挂好 EnemySpawner。", "好");
    }

    // 供命令行调用：-executeMethod SpawnerSetup.Batch
    public static void Batch()
    {
        Run();
    }

    static void Run()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        // 1. 找怪物（按组件找，不依赖对象名）
        var follow = Object.FindObjectOfType<EnemyFollow>();
        if (follow == null)
        {
            Debug.LogError("[SpawnerSetup] 场景里找不到带 EnemyFollow 的怪物");
            return;
        }
        GameObject enemy = follow.gameObject;

        // 2. 生成 / 复用预制体
        if (!AssetDatabase.IsValidFolder(PrefabDir)) AssetDatabase.CreateFolder("Assets", "Prefabs");

        string prefabPath = PrefabPath;
        if (PrefabUtility.IsPartOfAnyPrefab(enemy))
        {
            var src = PrefabUtility.GetCorrespondingObjectFromSource(enemy);
            prefabPath = AssetDatabase.GetAssetPath(src);
            Debug.Log($"[SpawnerSetup] 怪物已是预制体：{prefabPath}");
        }
        else
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
                AssetDatabase.DeleteAsset(prefabPath);
            PrefabUtility.SaveAsPrefabAssetAndConnect(enemy, prefabPath, InteractionMode.AutomatedAction);
            AssetDatabase.SaveAssets();
            Debug.Log($"[SpawnerSetup] 已生成预制体：{prefabPath}");
        }

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null) { Debug.LogError("[SpawnerSetup] 预制体创建失败"); return; }

        // 3. 建刷新点（挂在 SpawnPoints 根节点下）
        var rootGo = GameObject.Find("SpawnPoints");
        if (rootGo == null) rootGo = new GameObject("SpawnPoints");
        rootGo.transform.position = Vector3.zero;

        var list = new List<Transform>();
        for (int i = 0; i < SpawnPositions.Length; i++)
        {
            string nm = "SpawnPoint" + (i + 1);
            var t = rootGo.transform.Find(nm);
            GameObject go = t != null ? t.gameObject : new GameObject(nm);
            go.transform.SetParent(rootGo.transform, false);
            go.transform.position = new Vector3(SpawnPositions[i].x, SpawnPositions[i].y, 0f);
            list.Add(go.transform);
        }

        // 4. 建 Spawner 并连引用
        var spawnerGo = GameObject.Find("Spawner");
        if (spawnerGo == null) spawnerGo = new GameObject("Spawner");
        var spawner = spawnerGo.GetComponent<EnemySpawner>();
        if (spawner == null) spawner = spawnerGo.AddComponent<EnemySpawner>();

        spawner.enemyPrefab = prefab;
        spawner.spawnPoints = list.ToArray();
        spawner.interval = 3f;
        spawner.spawnOnStart = true;
        EditorUtility.SetDirty(spawner);

        // 5. 保存
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[SpawnerSetup] 完成：预制体 + 3 个刷新点 + Spawner 已就绪");
    }
}
