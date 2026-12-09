using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float knockbackSpeed = 8f;   // 被击退的初速度，Inspector 里可调
    public Rigidbody2D rb;
    public Animator anim;
    public SpriteRenderer spriteRenderer;
    private bool isKnockedBack;
    public Player_Combat player_Combat; // 引用 Player_Combat 脚本
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))   // J 键攻击
        {
            player_Combat.Attack(); // 调用 Player_Combat 脚本中的 Attack 方法
         }
    }
    


    // Start is called before the first frame update
    void Start()
    {
        // 如果没在 Inspector 里拖 SpriteRenderer，就自动获取当前物体上的
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (isKnockedBack)
        {
            // 被击退期间：玩家不能操控，速度慢慢衰减
            rb.velocity = Vector2.Lerp(rb.velocity, Vector2.zero, 10f * Time.fixedDeltaTime);
            if (rb.velocity.magnitude < 0.5f)
            {
                rb.velocity = Vector2.zero;
                isKnockedBack = false;   // 减速完成，恢复操控
            }
            return;
        }

        // 攻击 / 收招期间锁住移动：速度归零，动画回到待机
        if (player_Combat != null && player_Combat.IsAttacking)
        {
            rb.velocity = Vector2.zero;
            anim.SetFloat("horizontal", 0f);
            anim.SetFloat("vertical", 0f);
            return;
        }

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        anim.SetFloat("horizontal", Mathf.Abs(horizontal));
        anim.SetFloat("vertical", Mathf.Abs(vertical));
        rb.velocity = new Vector2(horizontal, vertical) * speed;

        Flip(horizontal);
    }

    // 根据水平移动方向翻转角色
    void Flip(float horizontal)
    {
        if (horizontal > 0.01f)
        {
            spriteRenderer.flipX = false;   // 向右移动，面向右
        }
        else if (horizontal < -0.01f)
        {
            spriteRenderer.flipX = true;    // 向左移动，面向左
        }
        // 接近 0（松开按键）时保持当前朝向不变
    }

    // 被怪物击中：从怪物位置向玩家的方向推开
    public void Knockback(Transform enemy)
    {
        isKnockedBack = true;
        // 归一化成纯方向，力度用 knockbackSpeed 控制（原来直接用距离当速度，离得越远推得越猛）
        Vector2 direction = ((Vector2)transform.position - (Vector2)enemy.position).normalized;
        rb.velocity = direction * knockbackSpeed;
    }
}
