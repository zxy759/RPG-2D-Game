using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{   public int expReward = 2; // 击杀敌人后获得的经验值    
    public delegate void MonsterDefeated(int exd);
    public static event MonsterDefeated OnMonsterDefeated;
    public int maxHealth = 3;
    public int currentHealth;

    [Header("死亡设置")]
    public bool destroyOnDeath = true; // 死后销毁整个物体（勾上）；不勾就只是隐藏，方便调试

    public bool IsDead { get { return currentHealth <= 0; } }

    void Awake()
    {
        currentHealth = maxHealth;
    }

    // 掉血传负数、回血传正数，用法和 PlayerHealth.ChangeHealth 一致
    // 玩家攻击命中时调用：enemyHealth.ChangeHealth(-1);
    public void ChangeHealth(int amount)
    {
        if (IsDead) return; // 已经死了，防止尸体继续挨打重复结算

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        OnMonsterDefeated?.Invoke(expReward); // ?. 防止没有订阅者时空引用
        if (AudioManager.Instance != null) AudioManager.Instance.PlayEnemyDie();
        // 以后要加死亡动画、掉落物品、音效，都写在这里
        if (destroyOnDeath) Destroy(gameObject);
        else gameObject.SetActive(false);
    }

    // 静态事件会在关闭 Domain Reload 时跨 Play 残留旧订阅，这里每次进入运行前清空
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStaticEvent()
    {
        OnMonsterDefeated = null;
    }
}
