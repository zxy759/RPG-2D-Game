using System;
using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth;
    public TMP_Text healthText;
    public Animator healthTextAnim;

    // 观察者模式：血量变化通知订阅者（参数：当前血量, 最大血量）
    public event Action<int, int> OnHealthChanged;

    // 死亡事件：给 GameOverUI 这类"关心玩家死没死"的对象订阅
    public event Action OnDied;

    public bool IsDead { get { return currentHealth <= 0; } }

    void Start()
    {
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        SetText();
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    // 掉血传负数、回血传正数
    public void ChangeHealth(int amount)
    {
        if (IsDead) return;                  // 已死亡，忽略后续伤害

        int before = currentHealth;
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        if (currentHealth == before) return; // 没有变化就不刷新

        SetText();
        if (healthTextAnim != null) healthTextAnim.Play("TextUpdate");
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (amount < 0 && AudioManager.Instance != null) AudioManager.Instance.PlayPlayerHurt();

        if (currentHealth <= 0) Die();
    }

    void SetText()
    {
        if (healthText != null) healthText.text = $"Hp:{currentHealth}/{maxHealth}";
    }

    void Die()
    {
        OnDied?.Invoke();            // 先通知（GameOverUI 会弹出面板并暂停）
        gameObject.SetActive(false); // 再隐藏玩家
    }
}
