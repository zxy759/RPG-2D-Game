# C# 面向对象学习笔记

> 结合《剑与荒墟》Unity 项目整理
> 涉及知识点：类与对象、属性、方法、继承、接口、访问修饰符

---

## 一、类与对象

### 1.1 概念

- **类（class）**：对一类事物的抽象描述，包含**字段**（数据）和**方法**（行为），是"模板"。
- **对象（object）**：类的实例，是"模板造出来的具体东西"。

```csharp
public class PlayerHealth : MonoBehaviour
{
    public int currentHealth;   // 字段：数据
    public int maxHealth;

    public void ChangeHealth(int amount)   // 方法：行为
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
    }
}
```

- `PlayerHealth` 是类（模板）；
- 场景里挂到 Player 上的那个组件，就是一个**对象**（实例）。

### 1.2 项目中的例子

| 类 | 对象（场景中的实例） | 职责 |
|---|---|---|
| `PlayerHealth` | Player 上的组件 | 管理玩家血量 |
| `EnemyFollow` | 每只怪物身上的组件 | 追击与攻击 |
| `AudioManager` | `Audio` 物体上的组件 | 全局音效 |

> **注意**：Unity 中脚本要挂到 GameObject 上才能成为"对象"，因为 `MonoBehaviour` 由引擎负责实例化。

---

## 二、属性（Property）

### 2.1 概念

属性是**带访问器（get / set）的成员**，本质是方法，但用起来像字段。

```csharp
public int Current { get; private set; }
```

- `get`：读取时执行的代码
- `set`：赋值时执行的代码
- `private set`：外部只能读，不能写

### 2.2 三种常见形态

```csharp
// ① 自动属性
public int Level { get; set; }

// ② 只读属性（外部只读）
public bool IsDead { get { return currentHealth <= 0; } }

// ③ 表达式体写法（C# 6+）
public bool IsDead => currentHealth <= 0;
```

### 2.3 项目中的例子

```csharp
// Player_Combat.cs
public bool IsAttacking { get; private set; }
```

`PlayerMovement` 每帧读它来判断"是否锁住移动"，但**只有 `Player_Combat` 自己能修改**——这就是封装。

```csharp
// PlayerHealth.cs
public bool IsDead { get { return currentHealth <= 0; } }
```

每次访问都实时计算，不需要额外维护一个 `bool isDead` 字段，避免两者不一致。

### 2.4 属性 vs 字段

| | 字段 | 属性 |
|---|---|---|
| 写法 | `public int hp;` | `public int Hp { get; set; }` |
| 能否加逻辑 | 不能 | 能（校验、懒加载、通知） |
| 能否控制读写 | 不能 | 能（`private set`） |
| 是否序列化到 Inspector | 是（public） | 是（public） |

---

## 三、方法（Method）

### 3.1 基本结构

```csharp
访问修饰符 返回值类型 方法名(参数列表)
{
    方法体
    return 返回值;   // 无返回值时用 void，可省略 return
}
```

```csharp
public void ChangeHealth(int amount)   // 无返回值
{
    currentHealth += amount;
}

public int GetDamage()                 // 有返回值
{
    return damage;
}
```

### 3.2 参数传递

| 方式 | 说明 | 例子 |
|---|---|---|
| 值传递 | 传副本，改不影响外部 | `int amount` |
| 引用传递 | 传引用，改会影响外部 | `ref` / `out` |
| 默认参数 | 不传就用默认值 | `float fade = 0.1f` |

### 3.3 方法重载（Overload）

同名方法、参数列表不同：

```csharp
public void TakeDamage(int amount) { }
public void TakeDamage(int amount, bool ignoreArmor) { }
```

### 3.4 静态方法

用 `static` 修饰，属于类而不是对象，直接用 `类名.方法()` 调用：

```csharp
// 项目中的静态事件订阅方法
private void OnEnable()  => EnemyHealth.OnMonsterDefeated += GainExperience;
```

### 3.5 项目中的方法设计

```csharp
// Player_Combat.cs —— 职责单一
public void Attack()      // 触发攻击（判断冷却、播动画、启协程）
public void DealDamage()  // 只负责判定伤害
```

拆成两个方法的好处：动画事件将来可以直接调用 `DealDamage()`，不用重复写判定逻辑。

---

## 四、继承（Inheritance）

### 4.1 概念

子类继承父类的字段和方法，可以扩展或重写父类行为。

```csharp
public class Animal
{
    public void Eat() { }
}

public class Dog : Animal   // Dog 继承 Animal
{
    public void Bark() { }
}
```

`Dog` 拥有 `Eat()` 和 `Bark()`。

### 4.2 项目中的继承

```csharp
public class PlayerHealth : MonoBehaviour
{
    ...
}
```

`MonoBehaviour` 是 Unity 所有脚本组件的基类。继承它之后，脚本才能：

- 挂到 GameObject 上
- 使用 `Awake` / `Start` / `Update` 等生命周期回调
- 访问 `gameObject`、`transform`、`GetComponent` 等成员

### 4.3 抽象类与虚方法

```csharp
public abstract class Unit
{
    public abstract void Attack();          // 抽象方法：子类必须实现
    public virtual void Move() { }          // 虚方法：子类可选重写
}
```

| 关键字 | 作用 |
|---|---|
| `abstract` | 抽象，不能实例化 |
| `virtual` | 允许子类重写 |
| `override` | 重写父类方法 |
| `sealed` | 禁止再被继承 |

### 4.4 继承 vs 组合

Unity 更推崇**组合**（挂多个组件）而不是深继承：

- 反例：`class BossEnemy : Enemy` → `class FlyingBoss : BossEnemy`（层级过深）
- 正例：Player 身上挂 `PlayerMovement`、`Player_Combat`、`PlayerHealth`、`HealthUI` 四个组件，各管一件事

---

## 五、接口（Interface）

### 5.1 概念

接口定义一组**行为契约**，只声明方法签名，不提供实现。类实现接口就必须实现全部成员。

```csharp
public interface IDamageable
{
    void TakeDamage(int amount);
    bool IsDead { get; }
}

public class EnemyHealth : MonoBehaviour, IDamageable
{
    public bool IsDead => currentHealth <= 0;
    public void TakeDamage(int amount) { ChangeHealth(-amount); }
}
```

### 5.2 接口的意义

- **多态**：不同类实现同一接口，可以统一处理
- **解耦**：调用方只依赖接口，不依赖具体类

```csharp
// 只关心"能不能挨打"，不关心是怪物还是木桶
public void Hit(IDamageable target)
{
    target.TakeDamage(10);
}
```

### 5.3 项目中的接口使用

项目目前**没有自定义接口**，但用到了 .NET 内置接口：

| 接口 | 用在哪 |
|---|---|
| `IEnumerator` | 所有协程方法的返回类型（如 `Player_Combat.AttackRoutine`） |
| `IEnumerable` | `foreach` 遍历集合 |

### 5.4 可改进点

现在 `Player_Combat` 用 `GetComponentInParent<EnemyHealth>()` 直接依赖具体类：

```csharp
EnemyHealth enemy = col.GetComponentInParent<EnemyHealth>();
if (enemy != null) enemy.ChangeHealth(-damage);
```

如果改成接口 `IDamageable`，那么以后加"可破坏的木桶""可击碎的石块"，攻击代码一行都不用改：

```csharp
IDamageable target = col.GetComponentInParent<IDamageable>();
if (target != null) target.TakeDamage(damage);
```

---

## 六、访问修饰符

| 修饰符 | 可见范围 |
|---|---|
| `public` | 任何地方 |
| `private` | 仅本类内部（默认） |
| `protected` | 本类及子类 |
| `internal` | 同一程序集 |
| `protected internal` | 并集 |

项目中的实践：

```csharp
public int maxHealth;                 // 需要在 Inspector 调，用 public
private Rigidbody2D rb;               // 内部使用，用 private
public bool IsAttacking { get; private set; }  // 对外只读
```

---

## 七、三大特性总结

| 特性 | 含义 | 项目中的体现 |
|---|---|---|
| **封装** | 隐藏内部细节，只暴露必要接口 | `IsAttacking` 私有 setter；`PlayerHealth` 不暴露 UI 引用 |
| **继承** | 复用父类能力 | 所有脚本继承 `MonoBehaviour` |
| **多态** | 同一接口不同实现 | `IDamageable`（可改进方向）、`GetComponent<T>` 按类型取组件 |

---

## 八、学习小结

1. **类**是模板，**对象**是实例；Unity 中脚本组件就是对象。
2. **属性**比公开字段安全，可以控制读写、加逻辑。
3. **方法**要职责单一：`Attack()` 管触发，`DealDamage()` 管判定。
4. **继承**适合"is-a"关系，Unity 更推荐**组合**（多组件）。
5. **接口**定义契约，能显著降低耦合，是本项目后续可以改进的方向。
6. 访问修饰符是**封装的第一道门**：能在 Inspector 调的用 `public`，纯内部状态用 `private`。
