# 地牢枪手 · Dungeon Gunner

一个 Unity **2D 俯视角 Roguelike 地牢射击**游戏：你是被困在地牢里的士兵，一路清怪、捡枪、活到最后，干掉骷髅 Boss 逃出地牢。

| 项目 | 说明 |
|---|---|
| 引擎 | Unity 2022.3.56f1c1（中国版） |
| 渲染 | 2D · URP · Tilemap |
| 类型 | 俯视角 Roguelike / 生存射击 |
| 场景 | 6 个（主菜单 / 游戏 / 角色选择 / 困难模式 / 最高分 / 操作说明） |
| 脚本规模 | 112 个 C# 脚本 |
| 平台 | Windows |

---

## 一、操作

| 按键 | 操作 |
|---|---|
| `W` `A` `S` `D` | 移动 |
| `鼠标左键` | 射击 |
| `鼠标右键` | 翻滚闪避 |
| `1` `2` … | 切换武器 |
| `Q` | 快速切换上一把武器 |
| `R` | 换弹 |
| `E` | 拾取物品 |

清空一个房间才会解锁通往下一个房间的门；宝箱里出枪和补给。活得越久、杀得越多，分数越高，结算后写进最高分榜。

---

## 二、系统构成

### 地牢程序化生成

| 脚本 | 职责 |
|---|---|
| `DungeonBuilder` | 按关卡配置拼装整层地牢 |
| `DungeonLevelSO` / `RoomTemplateSO` | 关卡与房间模板的数据（ScriptableObject），改配置就能改地牢规模 |
| `Room` / `InstantiatedRoom` | 房间实例与运行时状态 |
| `Doorway` / `Door` | 门与房间连接关系 |
| `ActivateRooms` | 进新房间时激活相邻房间的敌人与光照，其余休眠省性能 |

### 寻路与敌人

| 脚本 | 职责 |
|---|---|
| `AStar` / `NodeGraph` / `Node` / `GridNodes` | A\* 寻路，节点图由房间网格自动生成 |
| `EnemyMovementAI` / `EnemyWeaponAI` | 移动决策与开火决策分离 |
| `EnemySpawner` / `RoomEnemySpawnParameters` | 按房间配置刷怪 |
| `Enemy` / `EnemyDetailsSO` | 敌人属性数据驱动 |

### 战斗与物品

- `Health` / `HealthBar` / `DealContactDamage` / `ReceiveContactDamage` —— 伤害与血量，接口化（`IReceiveContactDamage`）而不是互相互相 `GetComponent`
- `Chest` / `ChestItem` / `ChestSpawner` —— 宝箱开启与掉落
- `DestroyableItem` / `Destroyed` / `DestroyedEvent` —— 可破坏物与环境事件
- `MoveItem` / `IUseable` —— 可拾取物的统一接口

### 表现与辅助

| 脚本 | 说明 |
|---|---|
| `LightFlicker` | 灯光闪烁，营造地牢氛围 |
| `MaterializeEffect` | 敌人生成时的「实体化」特效 |
| `Minimap` | 实时小地图 |
| `CinemachineTarget` / `ScreenCursor` | 摄像机跟随与鼠标准星 |
| `HealthBarEvent` / `Settings` | 血条事件广播、全局设置 |

---

## 三、场景

| 场景 | 用途 |
|---|---|
| `MainMenuScene` | 主菜单 |
| `InstructionsScene` | 操作说明 |
| `CharacterSelectorScene` | 选角色 |
| `MainGameScene` | 主游戏 |
| `HardModeScene` | 困难模式 |
| `HighScoreScene` | 最高分榜 |

---

## 四、实现上值得一提的几点

**房间休眠**
地牢整层一次性生成，但只有玩家所在和相邻的房间是活的。`ActivateRooms` 切换房间时才唤起身后的房间，这是同屏上百个敌人的前提下还能跑满帧的关键。

**数据驱动敌人与武器**
敌人的速度、血量、伤害、掉落都写在 `EnemyDetailsSO` 里。做新怪只需要配一份 SO + 一个预制体，不用写新脚本。

**接口解耦伤害**
伤害通过 `IReceiveContactDamage` / `IDealContactDamage` 传递，而不是让攻击方去 `GetComponent<Health>()`。这样以后加护盾、免疫、反射之类的机制不用改攻击方代码。

**A\* 而不是 NavMesh**
2D 俯视角 + 活动门，用网格 A\* 比 NavMesh 更可控，而且能精确处理「门开着才可通行」这种规则。

---

## 五、运行

用 Unity `2022.3.56f1c1` 打开，从 `MainMenuScene` 开始 Play。

---

## 六、致谢

本项目基于 Udemy 课程 **Dungeon Gunner Roguelike Development Course** 完成：

https://www.udemy.com/course/unity-2d-dungeon-gunner-roguelike-development-course/

课程作业性质的个人作品，仅用于学习交流。美术 / 音效素材版权归原课程与原作者所有，请勿商用。
