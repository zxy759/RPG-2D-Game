using System.Collections;
using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    // 字段名不要改（场景里已按这些名字存了数据）
    public Transform target;          // 追谁（Player）
    public float detectRange = 5f;    // 多远开始追
    public float stopDistance = 0.35f;// 追到多近停下（要小于两个碰撞体半径之和，才会真的碰到）
    public float moveSpeed = 2.5f;
    public float knockbackSpeed = 8f; // 被玩家击退的初速度，Inspector 里可调

    [Header("攻击设置")]
    public float attackRange = 0.9f;      // 离玩家多近开始攻击
    public float attackCooldown = 1.2f;   // 两次攻击的间隔（秒）
    public float attackHitDelay = 0.25f;  // 出手后多久判定命中（对准动画里武器挥到玩家那一帧的时间）
    public string attackState = "Enemy_Torch_Attack"; // 攻击动画的状态名，改成你 Animator 里的真实名字

    [Header("动画状态名（必须和 Animator 里的状态名一模一样）")]
    public string idleState = "Enemy_Torch_Idle";
    public string runState = "Enemy_Torch_Move";
    public float fadeTime = 0.1f;

    public enum EnemyState { Idle, Chase, Attack }

    Rigidbody2D rb;
    Animator anim;
    Enemy_Combat combat;
    int facing = 1;
    string currentState;
    bool attacking;        // 正在播攻击动画：期间站定不动、也不切换其他动画
    bool isKnockedBack;    // 正在被击退：期间不受追击/攻击逻辑控制
    float nextAttackTime;

    public EnemyState State { get; private set; }   // 当前行为，给以后其他脚本查询用

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        combat = GetComponent<Enemy_Combat>();
        if (rb == null) Debug.LogError($"{name} 上没有 Rigidbody2D，EnemyFollow 无法移动");
        if (combat == null) Debug.LogError($"{name} 上没有 Enemy_Combat，攻击不会造成伤害");

        // 没在 Inspector 里指定目标时，自动按 Tag 找玩家。
        // 这样复制怪物 / 用预制体批量生成时不用每只都手动拖 Target。
        if (target == null)
        {
            var player = GameObject.FindWithTag("Player");
            if (player != null) target = player.transform;
            else Debug.LogWarning($"{name} 找不到 Tag=Player 的物体，也没指定 Target，这只怪不会追人");
        }
    }

    void Start()
    {
        PlayState(idleState);
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        // 被击退期间：不被追击/攻击逻辑覆盖速度，慢慢减速到停
        if (isKnockedBack)
        {
            rb.velocity = Vector2.Lerp(rb.velocity, Vector2.zero, 10f * Time.fixedDeltaTime);
            if (rb.velocity.magnitude < 0.5f)
            {
                rb.velocity = Vector2.zero;
                isKnockedBack = false;   // 减速完成，恢复正常行为
            }
            return;
        }

        // 玩家不存在或已死亡：待机
        if (target == null || !target.gameObject.activeInHierarchy)
        {
            State = EnemyState.Idle;
            rb.velocity = Vector2.zero;
            if (!attacking) PlayState(idleState);
            return;
        }

        Vector2 toTarget = (Vector2)target.position - rb.position;
        float dist = toTarget.magnitude;
        Vector2 dir = toTarget.normalized;

        // 1. 攻击：进入攻击距离就站定出手（stopDistance 也算进攻击范围，防止两个值配反了）
        float attackReach = Mathf.Max(attackRange, stopDistance);
        if (dist <= attackReach)
        {
            State = EnemyState.Attack;
            rb.velocity = Vector2.zero;
            FaceTarget(dir);
            if (!attacking)
            {
                if (Time.time >= nextAttackTime) StartCoroutine(Attack());
                else PlayState(idleState); // 冷却中先待机，免得僵在攻击动画最后一帧
            }
            return;
        }

        // 2. 追击
        if (dist <= detectRange)
        {
            State = EnemyState.Chase;
            if (!attacking) // 收招期间不追，避免攻击动画里滑步
            {
                rb.velocity = dir * moveSpeed;
                PlayState(runState);
                FaceTarget(dir);
            }
            return;
        }

        // 3. 太远：待机
        State = EnemyState.Idle;
        rb.velocity = Vector2.zero;
        if (!attacking) PlayState(idleState);
    }

    // 播一遍攻击动画：用 Play 从头播（CrossFade 对正在播的同一状态不会重播）
    IEnumerator Attack()
    {
        if (anim == null) { attacking = false; yield break; }
        attacking = true;
        nextAttackTime = Time.time + attackCooldown;
        currentState = attackState;

        if (!anim.HasState(0, Animator.StringToHash(attackState)))
        {
            Debug.LogError($"{name} 的 Animator 里找不到状态 \"{attackState}\"，把 attackState 改成攻击动画的真实状态名");
            attacking = false;
            currentState = null;
            yield break;
        }

        anim.Play(attackState, 0, 0f);

        yield return null; // 等一帧让 Animator 真正切过去，才能读到动画时长
        float length = anim.GetCurrentAnimatorStateInfo(0).length;

        // 挥中瞬间结算伤害
        float hitWait = Mathf.Clamp(attackHitDelay, 0f, length);
        if (hitWait > 0f) yield return new WaitForSeconds(hitWait);
        if (combat != null && InAttackReach()) combat.DealDamage();

        // 剩下的收招时间播完再恢复
        float rest = length - hitWait;
        if (rest > 0f) yield return new WaitForSeconds(rest);

        attacking = false;
        currentState = null; // 置空，下一次攻击才能重新触发同一个状态
    }

    // 出手瞬间玩家还在攻击范围内才掉血
    bool InAttackReach()
    {
        return target != null
            && target.gameObject.activeInHierarchy
            && Vector2.Distance(rb.position, target.position) <= Mathf.Max(attackRange, stopDistance);
    }

    // 被玩家攻击命中：从玩家位置向自己的方向推开（用法和 PlayerMovement.Knockback 一致）
    public void Knockback(Transform attacker)
    {
        if (rb == null) return;
        isKnockedBack = true;
        Vector2 direction = (rb.position - (Vector2)attacker.position).normalized;
        rb.velocity = direction * knockbackSpeed;
    }

    void FaceTarget(Vector2 dir)
    {
        if (Mathf.Abs(dir.x) > 0.01f)
        {
            float sign = Mathf.Sign(dir.x);
            if (!Mathf.Approximately(sign, facing))
            {
                facing = (int)sign;
                Vector3 s = transform.localScale;
                s.x = Mathf.Abs(s.x) * facing;
                transform.localScale = s;
            }
        }
    }

    // 只在状态真正变化时切换，避免每帧重复触发导致动画卡在第 0 帧
    void PlayState(string stateName)
    {
        if (anim == null || string.IsNullOrEmpty(stateName) || currentState == stateName) return;
        currentState = stateName;
        anim.CrossFade(stateName, fadeTime);
    }
}
