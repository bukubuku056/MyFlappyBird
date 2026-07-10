# Flappy Bird 小鸟飞行

Unity 飞行躲避游戏，C# 编写。

## 玩法

- 按空格键让小鸟往上飞
- 不按空格小鸟会往下掉
- 穿过管道缝隙得 1 分
- 撞到管道或飞出屏幕游戏结束
- 游戏结束后显示最高分

## 用到的技术

- Rigidbody2D（重力 + 物理系统）
- Collider2D 碰撞体 + IsTrigger 触发器
- 协程 IEnumerator（定时生成管道）
- PlayerPrefs（存储最高分，关了游戏还在）
- Canvas + TextMeshPro（分数和 UI）
- 预制体 Prefab（管道模板复用）

## 脚本说明

- BirdController.cs — 挂小鸟上，空格飞行、碰撞死亡、穿过加分
- PipeSpawner.cs — 挂 Canvas 上，协程定时生成管道
- PipeMover.cs — 挂管道上，管道从右往左移动
- GameManager.cs — 挂 Canvas 上，计分、最高分、游戏结束

## 运行

用 Unity Hub 打开项目，双击 SampleScene 场景，点 Play 运行。
