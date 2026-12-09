using System.Collections;
using UnityEngine;

public class Player_Combat : MonoBehaviour
{
    public Animator anim;

    [Header("攻击设置")]
    public int damage = 1;
    public float hitRadius = 0.6f;       // 攻击判定半径（从判定圈中心算）
    public float hitOffset = 0.5f;       // 判定圈往面朝方向偏移多少，让攻击打在身前而不是自己身上
    public float hitDelay = 0.2f;        // 按下攻击后多久结算伤害（对准动画里武器挥出去的那一帧）
    public float attackRecover = 0.25f;  // 命中后到收招结束的时间，这段时间不能移动
    public float attackCooldown = 0.5f;  // 两次攻击的最小间隔（秒），防止连按 J 疯狂出手

    // 正在攻击（含收招）：PlayerMovement 会读这个值，攻击期间锁住移动
    public bool IsAttacking { get; private set; }

    SpriteRenderer spriteRenderer;
    float nextAttackTime;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // 由 PlayerMovement 按 J 键调用
    public void Attack()
    {
        if (IsAttacking) return;                 // 上一刀还没收完
        if (Time.time < nextAttackTime) return;  // 冷却中

        nextAttackTime = Time.time + attackCooldown;
        IsAttacking = true;

        if (anim != null) anim.SetTrigger("Attack");

        if (AudioManager.Instance != null) AudioManager.Instance.PlayAttack();

        StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        yield return new WaitForSeconds(hitDelay);   // 等武器挥出去
        DealDamage();

        if (attackRecover > 0f)
            yield return new WaitForSeconds(attackRecover); // 收招

        IsAttacking = false;
    }

    // 武器挥出的瞬间结算伤害；以后改成动画事件的话直接在动画帧上挂这个方法即可
    public void DealDamage()
    {
        // 判定圈放在角色面前：PlayerMovement 里 flipX == true 表示面朝左
        Vector2 center = transform.position;
        if (spriteRenderer != null && spriteRenderer.flipX) center.x -= hitOffset;
        else center.x += hitOffset;

        Collider2D[] hits = Physics2D.OverlapCircleAll(center, hitRadius);
        foreach (Collider2D col in hits)
        {
            EnemyHealth enemy = col.GetComponentInParent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.ChangeHealth(-damage);
                if (AudioManager.Instance != null) AudioManager.Instance.PlayHit();
                // 把敌人往远处推开，击退的具体实现和玩家被击退一样写在移动脚本里
                EnemyFollow follow = enemy.GetComponentInParent<EnemyFollow>();
                if (follow != null) follow.Knockback(transform);
                break; // 敌人身上有多个碰撞体时只结算一次，防止扣两滴血
            }
        }
    }

    // 在 Scene 视图里画出判定圈，方便调 hitRadius / hitOffset
    void OnDrawGizmosSelected()
    {
        Vector2 center = transform.position;
        var sr = spriteRenderer != null ? spriteRenderer : GetComponent<SpriteRenderer>();
        if (sr != null && sr.flipX) center.x -= hitOffset;
        else center.x += hitOffset;

        Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.6f);
        Gizmos.DrawWireSphere(center, hitRadius);
    }
}
