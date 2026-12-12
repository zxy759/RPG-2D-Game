using System;
using UnityEngine;

// 玩家血量：只负责数值与广播，不碰任何 UI
public class PlayerHealth : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth;

    // 观察者模式：血量变化通知订阅者（参数：当前血量, 最大血量）
    public event Action<int, int> OnHealthChanged;

    // 死亡事件：GameOverUI 订阅
    public event Action OnDied;

    public bool IsDead { get { return currentHealth <= 0; } }

    void Start()
    {
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);   // 让订阅者先拿到初始值
    }

    // 掉血传负数、回血传正数
    public void ChangeHealth(int amount)
    {
        if (IsDead) return;                  // 已死亡，忽略后续伤害

        int before = currentHealth;
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        if (currentHealth == before) return; // 没有变化就不广播

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (amount < 0 && AudioManager.Instance != null) AudioManager.Instance.PlayPlayerHurt();

        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        OnDied?.Invoke();            // 先通知（GameOverUI 会弹出面板并暂停）
        gameObject.SetActive(false); // 再隐藏玩家
    }
}
