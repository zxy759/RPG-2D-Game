using UnityEngine;

// 定点刷怪：在若干刷新点里随机挑一个生成怪物
// 可以被 WaveManager 接管（autoSpawn = false 时不再定时刷，只提供 SpawnOne()）
public class EnemySpawner : MonoBehaviour
{
    [Header("要刷的怪物（预制体）")]
    public GameObject enemyPrefab;

    [Header("刷新点（在里面随机挑一个）")]
    public Transform[] spawnPoints;

    [Header("时间设置")]
    public bool autoSpawn = true;     // 勾上：按 interval 自动刷；取消：由 WaveManager 控制
    public float interval = 3f;
    public bool spawnOnStart = true;

    float timer;

    void Start()
    {
        if (autoSpawn && spawnOnStart) SpawnOne();
    }

    void Update()
    {
        if (!autoSpawn) return;
        timer += Time.deltaTime;
        if (timer < interval) return;
        timer = 0f;
        SpawnOne();
    }

    // 返回生成的怪物；生成失败返回 null
    public GameObject SpawnOne()
    {
        if (enemyPrefab == null || spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning($"{name}：enemyPrefab 或 spawnPoints 没配置，无法刷怪");
            return null;
        }

        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
        return Instantiate(enemyPrefab, point.position, Quaternion.identity);
    }

    // 在 Scene 视图里把刷新点画出来
    void OnDrawGizmosSelected()
    {
        if (spawnPoints == null) return;
        Gizmos.color = new Color(0.2f, 1f, 0.4f, 0.8f);
        foreach (var p in spawnPoints)
        {
            if (p == null) continue;
            Gizmos.DrawWireSphere(p.position, 0.5f);
        }
    }
}
