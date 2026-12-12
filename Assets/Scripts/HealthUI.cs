using TMPro;
using UnityEngine;

// 血条 UI：订阅 PlayerHealth 的事件来刷新，让血量逻辑和显示彻底解耦
public class HealthUI : MonoBehaviour
{
    [Header("引用")]
    public PlayerHealth player;     // 拖 Player 进来
    public TMP_Text healthText;     // Hp 文本
    public Animator healthTextAnim; // 数字跳动的动画（可选）

    int lastShown = int.MinValue;

    void OnEnable()
    {
        if (player != null) player.OnHealthChanged += Refresh;
    }

    void OnDisable()
    {
        if (player != null) player.OnHealthChanged -= Refresh;
    }

    void Start()
    {
        // 订阅之前的初始值先同步一次
        if (player != null) Refresh(player.currentHealth, player.maxHealth);
    }

    void Refresh(int current, int max)
    {
        if (healthText != null) healthText.text = $"Hp:{current}/{max}";

        // 只有真正变化时才播动画（Start 的第一次刷新不播）
        if (lastShown != int.MinValue && current != lastShown && healthTextAnim != null)
            healthTextAnim.Play("TextUpdate");

        lastShown = current;
    }
}
