# C# 基本语法 · 顺序与循环 学习笔记

> 结合《剑与荒墟》Unity 项目整理
> 涉及知识点：变量与类型、运算符、顺序执行、分支、循环、数组与集合、Unity 生命周期顺序

---

## 一、变量与数据类型

### 1.1 值类型与引用类型

| 类型 | 分类 | 例子 |
|---|---|---|
| `int` / `float` / `bool` / `char` | 值类型（存值本身） | `int hp = 3;` |
| `string` / 数组 / 类 / 接口 | 引用类型（存地址） | `string name = "Player";` |

```csharp
int maxHealth = 3;        // 值类型
float speed = 2.5f;       // 注意 float 要加 f 后缀
bool isDead = false;
string sceneName = "SampleScene";
```

### 1.2 类型转换

```csharp
int a = 10;
float b = a;              // 隐式转换（小 → 大，安全）
int c = (int)3.7f;        // 显式转换（大 → 小，丢失精度，结果为 3）
int d = Mathf.RoundToInt(2.6f);   // 四舍五入 → 3
```

项目中的例子：

```csharp
expToLevel = Mathf.RoundToInt(expToLevel * expGrowthMultiplier);
```

### 1.3 常量与只读

```csharp
const int MAX_WAVE = 3;          // 编译期常量，不能改
readonly List<GameObject> list;   // 只能构造时赋值
```

---

## 二、运算符

| 类别 | 运算符 | 说明 |
|---|---|---|
| 算术 | `+ - * / %` | `%` 取余，`a % 2 == 0` 判断偶数 |
| 比较 | `== != > < >= <=` | 返回 `bool` |
| 逻辑 | `&& \|\| !` | 短路求值：`&&` 左边为 false 就不算右边 |
| 赋值 | `= += -= *= /=` | `hp -= 1` 等价 `hp = hp - 1` |
| 三元 | `条件 ? a : b` | 简写 if-else |
| 自增 | `++ --` | `i++` 先用后加，`++i` 先加后用 |

**短路求值在项目中的关键作用**：

```csharp
if (Instance != null && Instance != this) { ... }
```

如果 `Instance` 为 null，`&&` 右边**不会执行**，因此不会出现空引用。

---

## 三、顺序执行

### 3.1 代码从上到下

C# 代码默认**顺序执行**：除非遇到分支、循环、方法调用，否则一行接一行。

```csharp
int a = 1;      // 第 1 步
a = a + 2;      // 第 2 步，此时 a = 3
Debug.Log(a);   // 第 3 步，输出 3
```

### 3.2 Unity 的生命周期顺序

脚本中的"顺序"不仅指代码行，还包括 Unity 调用方法的顺序：

```
Awake()      → 物体加载时，最先执行（初始化引用）
OnEnable()   → 组件启用时（订阅事件）
Start()      → 第一帧渲染前（初始化数据）
Update()     → 每帧
FixedUpdate()→ 每 0.02 秒（物理相关）
OnDisable()  → 组件禁用时（退订事件）
OnDestroy()  → 物体销毁时
```

**项目中的顺序示例**：

```csharp
void Awake()   { rb = GetComponent<Rigidbody2D>(); }          // 先拿组件
void OnEnable(){ EnemyHealth.OnMonsterDefeated += GainExperience; } // 再订阅
void Start()   { UpdateUI(); }                                 // 最后初始化显示
```

顺序错了会怎样？如果在 `Start` 里才拿 `rb`，而 `Update` 在 `Start` 之前就被调用（同帧多次），就会空引用。

---

## 四、分支：if / switch

### 4.1 if-else

```csharp
if (dist > detectRange)
{
    // 太远，待机
}
else if (dist <= attackRange)
{
    // 进入攻击距离
}
else
{
    // 追击
}
```

项目中的实际用法（`EnemyFollow.FixedUpdate`）就是典型的**多分支状态判断**。

### 4.2 switch

```csharp
switch (state)
{
    case EnemyState.Idle:
        PlayIdle();
        break;
    case EnemyState.Chase:
        Chase();
        break;
    case EnemyState.Attack:
        Attack();
        break;
    default:
        break;
}
```

C# 8 起还支持 switch 表达式：

```csharp
string label = level switch
{
    0 => "新手",
    < 5 => "冒险者",
    _ => "老练"
};
```

### 4.3 提前返回（Guard Clause）

比层层嵌套更清晰：

```csharp
public void ChangeHealth(int amount)
{
    if (IsDead) return;                  // 死了就不处理
    if (amount == 0) return;             // 没有变化就不处理
    // 主逻辑
}
```

---

## 五、循环

### 5.1 for 循环

已知次数时使用：

```csharp
// 刷一波怪：刷 3 只
for (int i = 0; i < enemiesPerWave; i++)
{
    var e = spawner.SpawnOne();
}
```

结构：`for (初始化; 条件; 迭代)`，执行顺序是 初始化 → 判断 → 循环体 → 迭代 → 判断 …

### 5.2 while 循环

条件为真就一直循环：

```csharp
// WaveManager：等这一波怪全部被销毁
while (true)
{
    alive.RemoveAll(a => a == null);
    if (alive.Count == 0) break;
    yield return null;
}
```

注意 `yield return null`：在协程里每帧让出一次，否则会卡死主线程。

### 5.3 do-while

至少执行一次：

```csharp
int i = 0;
do { i++; } while (i < 3);   // 执行 3 次
```

### 5.4 foreach

遍历集合，不能修改集合内容：

```csharp
Collider2D[] hits = Physics2D.OverlapCircleAll(center, hitRadius);
foreach (Collider2D col in hits)
{
    EnemyHealth enemy = col.GetComponentInParent<EnemyHealth>();
    if (enemy != null)
    {
        enemy.ChangeHealth(-damage);
        break;               // 找到一个就停
    }
}
```

### 5.5 break 与 continue

| 关键字 | 作用 |
|---|---|
| `break` | 立即跳出**当前**循环（项目里用于"命中一个敌人就停止"） |
| `continue` | 跳过本次循环，进入下一次 |
| `return` | 直接结束**整个方法**（也常用于循环里提前退出） |

---

## 六、数组与集合

### 6.1 数组

```csharp
int[] scores = new int[5];          // 长度固定
Transform[] spawnPoints;            // 在 Inspector 里配置
spawnPoints[0].position;            // 用下标访问
spawnPoints.Length;                 // 长度
```

### 6.2 List（可变长度）

```csharp
List<GameObject> alive = new List<GameObject>();
alive.Add(enemy);                   // 添加
alive.RemoveAll(a => a == null);    // 条件删除
alive.Count;                        // 数量
```

### 6.3 Dictionary（键值对）

```csharp
Dictionary<string, int> scores = new Dictionary<string, int>();
scores["player"] = 100;
if (scores.TryGetValue("player", out int v)) { }
```

---

## 七、项目中的"顺序"实践

以一次攻击为例，完整顺序如下：

```
玩家按 J
  → PlayerMovement.Update 检测按键
      → Player_Combat.Attack()
          → 判断冷却（if）→ 设置 IsAttacking = true
          → 播放动画 + 音效
          → 启动协程 AttackRoutine()

AttackRoutine()
  → 等待 hitDelay（0.2 秒）
  → DealDamage()：foreach 遍历圆形范围内的碰撞体
      → 找到 EnemyHealth → ChangeHealth(-1)
          → 血量归零 → Die()
              → 广播事件（foreach 订阅者）
              → Destroy(gameObject)
  → 等待 attackRecover（0.25 秒）
  → IsAttacking = false（恢复移动）
```

这条链路上用到了：**顺序执行**（协程的 yield 让顺序跨帧）、**分支**（冷却判断、血量判断）、**循环**（foreach 遍历碰撞体）。

---

## 八、常见坑

| 坑 | 说明 | 正确做法 |
|---|---|---|
| `for` 越界 | `i <= array.Length` 会抛异常 | 用 `i < array.Length` |
| `foreach` 中修改集合 | 抛 `InvalidOperationException` | 先复制一份再遍历，或用 `for` 倒序删 |
| `while(true)` 没退出条件 | 卡死 Unity 主线程 | 必须有 `break`，协程里要 `yield` |
| float 精度比较 | `0.1f + 0.2f != 0.3f` | 用 `Mathf.Approximately(a, b)` |
| 整数除法 | `3 / 2 == 1`（不是 1.5） | 至少一边转 float：`3 / 2f` |

---

## 九、学习小结

1. **顺序执行**是默认规则；但 Unity 的**生命周期顺序**（Awake → OnEnable → Start → Update）更重要，初始化逻辑要放对位置。
2. **分支**优先用"提前返回"减少嵌套；状态判断可用 `switch` 或 `enum + if`。
3. **循环**选择看场景：次数固定用 `for`，条件驱动用 `while`，遍历集合用 `foreach`。
4. **`break` 与 `return`** 的区别要分清：前者退出循环，后者退出整个方法。
5. 在 Unity 里写 `while` 循环，**协程中必须 `yield return null`**，否则会卡死编辑器。
