using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 波次管理：每波刷 N 只，清完进下一波，全部清完 → 通关
public class WaveManager : MonoBehaviour
{
    [Header("引用")]
    public EnemySpawner spawner;
    public VictoryUI victoryUI;

    [Header("波次设置")]
    public int waveCount = 3;          // 一共几波
    public int enemiesPerWave = 3;     // 每波几只
    public float startDelay = 1f;      // 开局等待
    public float betweenWaveDelay = 2f;// 两波之间的间隔

    readonly List<GameObject> alive = new List<GameObject>();
    int waveIndex;

    void Awake()
    {
        // 交给波次管理器控制刷新，关掉 Spawner 自己的定时刷
        if (spawner != null) spawner.autoSpawn = false;
    }

    void Start()
    {
        StartCoroutine(RunWaves());
    }

    IEnumerator RunWaves()
    {
        yield return new WaitForSeconds(startDelay);

        for (waveIndex = 1; waveIndex <= waveCount; waveIndex++)
        {
            alive.Clear();
            for (int i = 0; i < enemiesPerWave; i++)
            {
                var e = spawner != null ? spawner.SpawnOne() : null;
                if (e != null) alive.Add(e);
            }

            Debug.Log($"[WaveManager] 第 {waveIndex} / {waveCount} 波开始，敌人 {alive.Count} 只");

            // 等这一波全部被销毁
            while (true)
            {
                alive.RemoveAll(a => a == null);   // Unity 的伪 null 判断，物体被 Destroy 后为 null
                if (alive.Count == 0) break;
                yield return null;
            }

            Debug.Log($"[WaveManager] 第 {waveIndex} 波清空");
            if (AudioManager.Instance != null) AudioManager.Instance.PlayWaveClear();

            if (waveIndex < waveCount) yield return new WaitForSeconds(betweenWaveDelay);
        }

        Debug.Log("[WaveManager] 全部波次完成，通关");
        if (victoryUI != null) victoryUI.Show();
        else Debug.LogWarning("[WaveManager] 没有设置 VictoryUI，通关面板不会出现");
    }
}
