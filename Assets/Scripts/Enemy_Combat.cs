using UnityEngine;

public class Enemy_Combat : MonoBehaviour
{
    public int damage = 1;
    public float hitRadius = 0.9f;   // 命中判定半径（从怪物中心算，要罩得住攻击距离内的玩家）

    // 由 EnemyFollow 在攻击动画“挥中”的瞬间调用。
    // 原来“贴着玩家碰撞就持续扣血”的逻辑已移除，改成攻击命中才扣血，
    // 否则攻击动画还没播完人就掉血、或者撞一下掉两次血。
    public void DealDamage()
    {
        // 以怪物为中心画个圈，圈里带 PlayerHealth 的就是玩家
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, hitRadius);
        foreach (Collider2D col in hits)
        {
            PlayerHealth player = col.GetComponentInParent<PlayerHealth>();
            if (player != null)
            {
                player.ChangeHealth(-damage);
                if (AudioManager.Instance != null) AudioManager.Instance.PlayPlayerHurt();
                // 从找到的 player 身上取 PlayerMovement（hits[0] 经常是怪物自己的碰撞体，取不到会报空引用）
                PlayerMovement movement = player.GetComponent<PlayerMovement>();
                if (movement != null) movement.Knockback(transform);
                break; // 玩家身上有多个碰撞体时只结算一次，防止扣两次血
            }
        }
    }
}
