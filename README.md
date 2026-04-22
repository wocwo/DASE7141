# WasteSort 优化包

本目录是基于你原有 `WasteSort` Unity 工程做的一版**打击感 + 分类机制 + BGM + 差异化胜负UI**优化。所有文件按 Unity 工程结构组织好了，直接拖进工程覆盖即可。

---

## 目录结构

```
WasteSort_Optimized/
├── Assets/
│   ├── Script/
│   │   ├── GarbageCategory.cs        [新] 分类枚举
│   │   ├── GarbageItem.cs            [新] 挂垃圾Prefab上，标记其分类
│   │   ├── GarbageBin.cs             [新] 挂垃圾桶上，标记接收分类 + 命中闪光
│   │   ├── AudioManager.cs           [新] 全局BGM+SFX单例
│   │   ├── CameraShake.cs            [新] 主相机抖屏
│   │   ├── ScorePopup.cs             [新] 飘字 + 飘字生成器
│   │   ├── PlayingManager.cs         [重写] 分类判定+连击+打击感
│   │   ├── UIManager.cs              [重写] 扣时间/连击/胜负UI/红闪/pop动画
│   │   ├── DragItem.cs               [轻改] 加命名空间 + 容错
│   │   ├── DragForce.cs              [轻改] 加命名空间
│   │   ├── StartScene.cs             [轻改] 点击音效+自动拉起AudioManager
│   │   └── GarbageTriggerListener.cs [轻改] 加命名空间
│   └── Audio/                        [新] 11 个占位 WAV（8-bit风格）
│       ├── BGM_Gameplay.wav  / BGM_Victory.wav / BGM_Defeat.wav
│       ├── hit_correct.wav / hit_wrong.wav / miss.wav
│       ├── win.wav / lose.wav / combo.wav / click.wav / tick.wav
└── README.md
```

⚠️ 所有脚本都挪到了 `namespace WasteSort`。如果你旧场景里有其它 `.cs` 引用这些类，记得加 `using WasteSort;`。

---

## 主要改动清单

**打击感（Juice）**
- 分类正确：绿色桶闪 + 相机轻抖 + "+1 x3 COMBO!" 绿字飘上 + Score 文本 pop 放大
- 分类错误：红色桶闪 + 相机大力抖 + "−5s 分类错误!" 红字飘上 + 整屏红闪
- Miss（砸地板）：黄字 "Miss" + 低闷音，不扣分（忠实 PRD 原设计）
- 最后 10 秒倒计时文字变红 + 每秒 tick 音

**分类机制（PRD 里写了但旧版没实现）**
- `GarbageCategory` 枚举：Recyclable / Hazardous / FoodWaste / Other
- 每个垃圾 Prefab 挂 `GarbageItem`，指定它的类别
- 每个垃圾桶挂 `GarbageBin`，指定它接受的类别
- 正确 = 加分 + 连击递增；错误 = 扣 5 秒 + 连击清零

**连击系统**
- `comboStep=3, maxMultiplier=4`：每连对 3 次，单次得分 +1 倍，最高 4 倍
- 连击 5、10、15... 触发 combo.wav
- 连击越高，hit_correct 音调越高（最多升 1 个八度）

**差异化胜负 UI**（都在 playing 场景里，不用新建场景）
- 胜利：显示 `victoryPanel`（你自己设计金色/烟花风），切 BGM 到 `bgmVictory`，播 win.wav
- 失败：显示 `defeatPanel`（灰暗风），切 BGM 到 `bgmDefeat`，播 lose.wav
- 结算页新增：最终分、最大连击、S/A/B/C 评级

**音频**
- 单例 `AudioManager`，跨场景不销毁
- BGM 用双 AudioSource 做交叉淡入淡出（0.6s）
- 所有 11 个音频都是程序合成的 8-bit 风格占位音，可直接听

---

## 集成步骤（10 分钟）

### 1. 覆盖脚本 ⚠️ 重要

**修改的 6 个旧脚本**（PlayingManager / UIManager / DragItem / DragForce / StartScene / GarbageTriggerListener）：
**不要**直接删旧文件再拖新的——那会生成新的 `.meta` GUID，场景里所有引用会变 "Missing Script"。正确做法：在 Unity 里双击打开旧 `.cs`，全选删光，把本目录里同名文件的内容粘贴进去，保存。

**新增的 6 个脚本**（GarbageCategory / GarbageItem / GarbageBin / AudioManager / CameraShake / ScorePopup）：
直接拖进 `Assets/Script/` 即可，Unity 会生成新的 `.meta`。

### 2. 导入音频

把 `Assets/Audio/` 整个拖进工程的 `Assets/` 下。Unity 会自动生成 `.meta`。

### 3. 创建 AudioManager Prefab

1. 在 Hierarchy 里新建空物体，命名 `AudioManager`
2. 挂 `AudioManager.cs`
3. Inspector 里把 `Assets/Audio/` 的 WAV 拖到对应字段：
   - BgmGameplay ← `BGM_Gameplay.wav`
   - BgmVictory ← `BGM_Victory.wav`
   - BgmDefeat ← `BGM_Defeat.wav`
   - SfxHitCorrect ← `hit_correct.wav`
   - SfxHitWrong ← `hit_wrong.wav`
   - SfxMiss ← `miss.wav`
   - SfxWin ← `win.wav`
   - SfxLose ← `lose.wav`
   - SfxClick ← `click.wav`
   - SfxTick ← `tick.wav`
   - SfxCombo ← `combo.wav`
4. 把这个物体拖到 Project 里做成 Prefab，比如 `Assets/Prefabs/AudioManager.prefab`
5. 在 Start 场景和 playing 场景里各放一个（单例会自动去重 + DontDestroyOnLoad）
6. 把这个 Prefab 拖到 Start 场景 StartScene 脚本的 `audioManagerPrefab` 字段上（兜底）

### 4. 给垃圾 Prefab 标分类

打开 `Assets/Prefabs/apple.prefab`：
- 挂上 `GarbageItem` 组件
- Category 选 `FoodWaste`
- DisplayName 填 "果核"

`Assets/Prefabs/cup.prefab`：
- GarbageItem → Category = `Recyclable`, DisplayName = "纸杯"

`Assets/Prefabs/battery.prefab`：
- GarbageItem → Category = `Hazardous`, DisplayName = "小电池"

### 5. 复制出 3 个垃圾桶

打开 `playing` 场景：
1. 找到原来那个垃圾桶 GameObject，挂 `GarbageBin` 组件，AcceptCategory 先选 `Recyclable`（可回收 / 蓝色）
2. 把它复制 2 份，分别改成 `Hazardous`（有害 / 红色）和 `FoodWaste`（厨余 / 绿色）
3. 3 个桶在场景里沿 X 轴拉开距离（比如 -3 / 0 / +3）
4. 每个桶的 `BodyRenderer` 字段拖它自己的 Mesh Renderer（用于命中闪光）
5. 确保 3 个桶都保留 Tag = `garbagebucket`（旧逻辑依赖这个 Tag 触发 OnTriggerEnter，新逻辑在 Tag 命中后再用 GarbageBin 组件判分类）
6. 每个桶可以贴个 UI 文字标注"可回收"/"有害"/"厨余"，帮玩家判断

### 6. UIManager 新字段

Canvas 下 UIManager 组件，除了旧字段，新增几个：
- `TextCombo` ← 在 HUD 创建一个 TMP_Text，屏幕顶部中央，字号大，Outline 加红/橙描边
- `TextTarget`（可选）← 标目标分 "Target: 15"
- `EndUI` ← 结算面板根（继续用旧的）
- `VictoryPanel` ← 在 EndUI 下新建的子物体，金色背景 + "环保小卫士！"标题 + 烟花 ParticleSystem（可选）
- `DefeatPanel` ← 在 EndUI 下新建的另一个子物体，灰暗背景 + "垃圾没分好..." 标题
- `TextFinalScore` / `TextFinalCombo` / `TextGrade` ← 结算页上 3 个 TMP_Text
- `ScreenDamageFlash` ← 新建一个全屏 Image，红色，锚点拉满，初始 alpha=0，**取消勾选 Raycast Target**（否则会挡点击）

### 7. PlayingManager 新字段

- `WrongPenaltySeconds = 5`（默认 5 秒）
- `ComboStep = 3` / `MaxMultiplier = 4`
- `ShakeAmpCorrect = 0.06` / `ShakeDurCorrect = 0.1`
- `ShakeAmpWrong = 0.18` / `ShakeDurWrong = 0.25`
- `PopupSpawner`（可选）← 下面步骤做完再挂

### 8. 做飘字 Prefab + Spawner（可选但强推）

1. Canvas 下建一个空 Image/Empty，命名 `ScorePopupPrefab`，加一个 TMP_Text 子物体，字号 60，Outline 0.2
2. 在根上挂 `ScorePopup` 组件
3. 拖成 Prefab，删掉场景里那份
4. Canvas 下再建一个空物体叫 `PopupAnchor`，定位在屏幕顶部中央；挂 `ScorePopupSpawner` 组件，PopupPrefab 字段拖刚才的 Prefab
5. PlayingManager 的 `PopupSpawner` 字段拖这个 PopupAnchor

### 9. CameraShake

选 Main Camera → 挂 `CameraShake` 组件。完事。

### 10. 开始场景按钮

StartScene 脚本 Inspector：
- `AudioManagerPrefab` 拖第 3 步做的 Prefab

---

## 快速验证清单

进入 playing 场景，Play 后应该：

1. ✅ 一开场听到 BGM_Gameplay 循环播放
2. ✅ 拖垃圾扔对桶：绿色桶闪 + 相机轻抖 + 顶部 "+1" 绿字 + 正确音（连击到第 3 次开始显示 COMBO）
3. ✅ 扔错桶：红色桶闪 + 相机大幅抖 + 屏幕红闪一下 + "-5s" 红字 + 倒计时立刻扣 5 秒
4. ✅ 扔到地板：黄 "Miss" 字 + 闷音，不扣分不扣时
5. ✅ 倒计时 ≤ 10s：时间数字变红 + 每秒 tick 音
6. ✅ 时间到 + 得分 ≥ 15：VictoryPanel 亮，切 BGM_Victory，播 win.wav
7. ✅ 时间到 + 得分 < 15：DefeatPanel 亮，切 BGM_Defeat，播 lose.wav

---

## 可能遇到的问题

**编译报错 "The type or namespace name 'XXX' could not be found"**
→ 旧脚本文件没删干净，和新脚本重名冲突。确保 Script 目录下每个类只有一份。

**BGM 不播**
→ 检查 AudioManager 有没有在场景里实例化；AudioSource 的 volume 是否被 master/bgmVolume 乘到 0。

**桶闪不起来**
→ 检查 GarbageBin 的 BodyRenderer 字段有没有拖。URP 项目的材质用的是 `_BaseColor`，Built-in 用的是 `_Color`，代码两种都支持了。

**抖屏没反应**
→ CameraShake 要挂在相机**本身**，不是父物体。

**飘字显示不出来**
→ PopupAnchor 必须在 Canvas 下，且 RectTransform anchoredPosition 合理；Prefab 的 TMP_Text 必须有 FontAsset。

---

## 占位音频说明

`Assets/Audio/` 下 11 个 WAV 是我用 Python `wave` 模块程序合成的 8-bit 风格占位音，直接能用。风格偏FC/GB 复古。如果不想要这种味道：
- BGM 可以换成任何 30-60 秒的 `.ogg` / `.mp3`
- SFX 可以去 [freesound.org](https://freesound.org) 找 CC0 的素材替换
- 替换时**保持文件名**就不用改 Inspector 引用
