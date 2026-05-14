# 2D Pixel Art Adventure Game - 像素风冒险游戏

基于《2D像素风冒险游戏核心体验设计文档》实现的横版卷轴冒险游戏。

## 游戏特色

### 🎮 休闲友好的"黄金手感"
- **非线性加速曲线** (Ease-Out): 起步响应迅速，接近目标速度时平滑减速
- **非线性减速曲线** (Ease-In): 开始慢刹，最后快停，手感自然
- **可变跳跃高度**: 按住跳跃键 = 更高跳跃，松开 = 快速下落

### 🛡️ 五大宽容机制
1. **土狼时间 (Coyote Time)**: 离开平台后0.1秒内仍可跳跃
2. **跳跃缓冲 (Jump Buffer)**: 落地前0.12秒预输入跳跃
3. **边缘修正 (Corner Correction)**: 碰撞头部时自动滑向空隙
4. **头部碰撞校正 (Head Collision Fix)**: 防止站立时跳起卡头
5. **单向跳台宽容 (One-way Platform Grace)**: 穿越单向平台时的额外宽容

### 🎨 像素完美渲染
- 像素单位对齐
- 摄像机位置取整
- Point(最近邻)过滤模式
- 禁用抗锯齿
- 固定整数缩放倍率

### 🌲 森林暖阳配色
- 背景色: #2D1B2E (深林暗色)
- 环境光: #8B7355 (暖月光)
- 三层光照系统: 环境光 + 局部光源 + 边缘光

## 项目结构

```
Assets/
├── Scripts/
│   ├── Player/          # 玩家控制相关
│   │   ├── PlayerController.cs       # 核心移动系统 (含5大宽容机制)
│   │   ├── PlayerAnimationController.cs  # 动画状态机
│   │   └── PlayerInputHandler.cs     # 输入处理 (支持新旧输入系统)
│   ├── Camera/          # 摄像机相关
│   │   └── PixelPerfectCamera.cs     # 像素完美摄像机
│   ├── Platform/        # 平台系统
│   │   ├── OneWayPlatform.cs         # 单向跳台
│   │   └── MovingPlatform.cs         # 移动平台
│   ├── Game/            # 游戏逻辑
│   │   ├── GameManager.cs            # 游戏管理器
│   │   ├── Checkpoint.cs             # 检查点
│   │   ├── Collectible.cs            # 可收集物
│   │   ├── Hazard.cs                 # 危险区域
│   │   └── LevelExit.cs              # 关卡终点
│   ├── Core/            # 核心系统
│   │   ├── PixelPerfectSprite.cs     # 像素完美精灵
│   │   └── PixelPerfectSettings.cs   # 全局像素完美设置
│   ├── UI/              # 界面系统
│   │   └── UIManager.cs             # UI管理器
│   └── Audio/           # 音频系统
│       └── AudioManager.cs          # 音频管理器
├── Materials/
│   └── PixelLight2D.shader          # 像素风光照着色器
├── Editor/
│   └── PixelSpriteGenerator.cs      # 测试精灵生成器
├── Scenes/
│   └── Level_01.unity               # 第一关场景
├── Sprites/             # 精灵素材目录
├── Animations/          # 动画剪辑目录
└── Prefabs/             # 预制体目录
```

## 开发环境

- **Unity版本**: 2022.3.20f1 (LTS)
- **渲染管线**: Built-in Render Pipeline
- **输入系统**: Unity Input System (兼容旧输入系统)
- **目标平台**: PC / Mobile

## 使用说明

1. 使用 Unity 2022.3.x 打开项目
2. 打开 `Assets/Scenes/Level_01.unity` 场景
3. 点击菜单 `Tools > Pixel Adventure > Generate Test Sprites` 生成测试素材
4. 运行游戏

## 参数调优

所有核心参数均可在Inspector面板中调整：

| 参数 | 默认值 | 说明 |
|------|--------|------|
| maxSpeed | 160 | 最大移动速度 (像素/秒) |
| acceleration | 800 | 加速度 |
| deceleration | 600 | 减速度 |
| jumpForce | 320 | 跳跃初速度 |
| jumpGravityMultiplier | 0.6 | 按住跳跃键重力倍率 |
| fallGravityMultiplier | 2.0 | 下落重力倍率 |
| coyoteTimeDuration | 0.1s | 土狼时间窗口 |
| jumpBufferDuration | 0.12s | 跳跃缓冲窗口 |
| cornerCorrectionDistance | 4px | 边缘修正距离 |

## 设计文档

详细设计文档请参考: `2D像素风冒险游戏_核心体验设计文档.docx`
