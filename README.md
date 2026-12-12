# 剑与荒墟 · 2D RPG

一个 Unity 2D 俯视角动作 RPG 小项目：**打怪 → 加经验 → 升级 → 清波次通关**。

> 课程作业 · Unity 2022.3.62f3c1 · URP 2D

---

## 玩法

| 操作 | 按键 |
|---|---|
| 移动 | `W` `A` `S` `D` |
| 攻击 | `J` |
| 暂停 | `Esc` |

**目标**：清空 3 波敌人（每波 3 只）即通关；生命值归零则失败，可重新开始。

---

## 已实现功能

**玩家**
- 八方向移动、朝向翻转、受击击退与恢复
- 攻击：动画触发 → 0.2s 后圆形范围判定 → 伤害 + 击退敌人
- 攻击/收招期间锁定移动
- 血量显示、死亡处理

**敌人**
- 追击 / 攻击 / 被击退 状态机
- 距离检测（发现 5 格、攻击 0.9 格）
- 攻击动画对齐命中时机
- 死亡广播经验给等级系统
- 定点刷怪 + 波次控制

**系统**
- ⭐ 经验与等级：击杀得经验、每级阈值 ×1.2、Slider + 文本实时刷新
- 音效：挥砍 / 命中 / 死亡 / 受伤 / 清波
- 暂停菜单、死亡结算、通关面板、主菜单
- 多层 Tilemap（地面 / 高台 / 碰撞）+ 高台上下切换碰撞
- Cinemachine 相机跟随

---

## 技术要点

| 技术 | 用在哪 |
|---|---|
| **观察者模式（C# `event` / `Action`）** | 血量变化、玩家死亡、敌人死亡 → 经验系统 |
| **静态事件 `static event`** | 敌人动态生成，需全局广播击杀 |
| **协程（`IEnumerator` / `yield`）** | 攻击延迟判定、波次间隔 |
| **有限状态机（`enum`）** | 敌人 Idle / Chase / Attack |
| **单例 + `DontDestroyOnLoad`** | `AudioManager` 跨场景播放 |
| **物理查询 `OverlapCircleAll`** | 攻击命中判定 |
| **组件化 + 依赖注入** | 脚本之间通过 Inspector 引用解耦 |

> 详细代码讲解见 `Assets/Scripts/代码讲解.md`（含 35+ 条术语的中英对照解释）。
> 作业文档：`Docs/观察者模式总结.md`、`Docs/单例模式总结.md`。

---

## 目录结构

```
Assets/
├─ Scripts/            16 个 C# 脚本
│  ├─ PlayerMovement.cs     移动、朝向、击退
│  ├─ Player_Combat.cs      攻击与判定
│  ├─ PlayerHealth.cs       血量 + 事件
│  ├─ HealthUI.cs           订阅血量事件，刷新 Hp 文本
│  ├─ EnemyFollow.cs        敌人 AI
│  ├─ Enemy_Combat.cs       敌人命中判定
│  ├─ EnemyHealth.cs        敌人血量 + 死亡广播
│  ├─ EnemySpawner.cs       定点刷怪
│  ├─ WaveManager.cs        波次与通关
│  ├─ ExpManager.cs         ⭐ 经验等级
│  ├─ AudioManager.cs       音效单例
│  ├─ PauseMenu.cs          ESC 暂停
│  ├─ GameOverUI.cs         死亡结算
│  ├─ VictoryUI.cs          通关面板
│  ├─ MainMenu.cs           主菜单
│  └─ Elevation_Entry/Exit.cs  高台碰撞开关
├─ Scenes/             MainMenu.unity / SampleScene.unity
├─ Sprites/            角色、瓦片、地形
├─ Audio/              音效 wav
├─ Fonts/              中文字体
└─ Settings/           URP 配置
```

---

## 如何运行

1. 用 **Unity 2022.3.62f3c1**（或 2022.3.x）打开项目
2. 打开 `Assets/Scenes/MainMenu.unity`
3. 点 **Play**

> 首次打开会重建 `Library`，需要几分钟。
> 打包运行：`File → Build Settings`，场景顺序 `MainMenu(0)`、`SampleScene(1)`。

---

## 资源来源

- 美术：**Tiny Swords**（Pixel Frog，免费商用）
- 背景音乐：**Relaxing Chiptune Music** — migfus20（[OpenGameArt](https://opengameart.org/content/relaxing-chiptune-music-0)，CC BY 4.0）
- 音效：项目内程序生成（可替换 `Assets/Audio/*.wav`）
- 字体：SimHei（仅用于课程作业，公开发布请替换为开源字体）

---

## 已知问题 / 待办

- [ ] 敌人无寻路，遇墙会卡住
- [ ] 升级只涨数字，未提升属性
- [ ] 无存档系统
- [ ] 无伤害飘字、受击闪白
- [ ] `ExpManager` 里保留了回车加经验的调试代码

