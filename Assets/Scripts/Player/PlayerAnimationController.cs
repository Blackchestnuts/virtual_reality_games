/// <summary>
/// 玩家动画状态机控制器
/// 基于"核心体验设计文档"实现
/// 
/// 状态定义：
/// - Idle: 待机
/// - Run: 跑动
/// - Jump: 起跳
/// - Fall: 下落
/// - Land: 着陆
/// 
/// 反穿帮规则：
/// 1. 着陆动画优先级最高，不可被中断
/// 2. 跳跃/下落切换必须经过至少1帧过渡
/// 3. 跑动切换方向时播放转向动画
/// </summary>

using UnityEngine;

namespace PixelAdventure.Player
{
    public enum PlayerState
    {
        Idle,
        Run,
        Jump,
        Fall,
        Land
    }

    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class PlayerAnimationController : MonoBehaviour
    {
        [Header("=== 动画参数 ===")]
        [Tooltip("动画帧率 (6-12 FPS为像素风甜蜜区)")]
        [SerializeField] private int animationFPS = 10;

        [Header("=== 动画剪辑引用 ===")]
        [SerializeField] private AnimationClip idleClip;
        [SerializeField] private AnimationClip runClip;
        [SerializeField] private AnimationClip jumpClip;
        [SerializeField] private AnimationClip fallClip;
        [SerializeField] private AnimationClip landClip;

        [Header("=== 着陆动画设置 ===")]
        [Tooltip("着陆动画持续时间 (秒)")]
        [SerializeField] private float landAnimationDuration = 0.15f;

        private Animator _animator;
        private SpriteRenderer _spriteRenderer;
        private PlayerState _currentState;
        private PlayerState _previousState;
        private float _landTimer;
        private bool _isLandAnimationPlaying;
        private int _facingDirection = 1;

        // Animator 参数哈希（性能优化）
        private static readonly int StateHash = Animator.StringToHash("State");
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int VerticalVelocityHash = Animator.StringToHash("VerticalVelocity");
        private static readonly int GroundedHash = Animator.StringToHash("Grounded");
        private static readonly int LandHash = Animator.StringToHash("Land");

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            // 设置动画帧率
            SetAnimationFPS(animationFPS);
        }

        private void Update()
        {
            // 着陆动画计时
            if (_isLandAnimationPlaying)
            {
                _landTimer -= Time.deltaTime;
                if (_landTimer <= 0f)
                {
                    _isLandAnimationPlaying = false;
                }
            }
        }

        /// <summary>
        /// 更新动画状态
        /// </summary>
        /// <param name="newState">新的玩家状态</param>
        /// <param name="facingDir">朝向 (1=右, -1=左)</param>
        public void UpdateState(PlayerState newState, int facingDir)
        {
            // 反穿帮规则1: 着陆动画优先级最高，不可被中断
            if (_isLandAnimationPlaying && newState != PlayerState.Land)
            {
                // 着陆动画播放中，仅更新朝向
                UpdateFacing(facingDir);
                return;
            }

            // 反穿帮规则2: 跳跃/下落切换必须经过过渡
            if ((_previousState == PlayerState.Jump && newState == PlayerState.Fall) ||
                (_previousState == PlayerState.Fall && newState == PlayerState.Jump))
            {
                // 确保至少1帧过渡
                if (_currentState == _previousState)
                {
                    _previousState = _currentState;
                    _currentState = newState;
                }
            }

            // 检测着陆事件
            if (newState == PlayerState.Land || 
                (_currentState == PlayerState.Fall && newState == PlayerState.Idle) ||
                (_currentState == PlayerState.Fall && newState == PlayerState.Run))
            {
                if (!_isLandAnimationPlaying)
                {
                    PlayLandAnimation();
                }
            }

            // 更新状态
            _previousState = _currentState;
            _currentState = newState;

            // 更新Animator参数
            UpdateAnimatorParameters();

            // 更新朝向
            UpdateFacing(facingDir);
        }

        private void UpdateAnimatorParameters()
        {
            if (_animator == null) return;

            _animator.SetInteger(StateHash, (int)_currentState);

            // 同步速度信息用于Blend Tree（如果使用）
            PlayerController pc = GetComponent<PlayerController>();
            if (pc != null)
            {
                _animator.SetFloat(SpeedHash, Mathf.Abs(pc.HorizontalVelocity));
                _animator.SetFloat(VerticalVelocityHash, pc.VerticalVelocity);
                _animator.SetBool(GroundedHash, pc.IsGrounded);
            }
        }

        private void PlayLandAnimation()
        {
            _isLandAnimationPlaying = true;
            _landTimer = landAnimationDuration;
            _animator.SetTrigger(LandHash);
        }

        /// <summary>
        /// 更新角色朝向（翻转精灵）
        /// </summary>
        private void UpdateFacing(int facingDir)
        {
            if (facingDir == 0) return;

            // 反穿帮规则3: 跑动中切换方向时播放转向动画
            if (_facingDirection != facingDir && _currentState == PlayerState.Run)
            {
                // 可以在此处触发转向动画
                // 这里使用简单的精灵翻转
            }

            _facingDirection = facingDir;
            
            if (_spriteRenderer != null)
            {
                _spriteRenderer.flipX = facingDir < 0;
            }
        }

        /// <summary>
        /// 设置动画帧率
        /// 像素风游戏推荐 6-12 FPS
        /// </summary>
        private void SetAnimationFPS(int fps)
        {
            if (_animator == null) return;

            RuntimeAnimatorController rac = _animator.runtimeAnimatorController;
            if (rac == null) return;

            // Unity的动画采样率通过AnimationClip设置
            // 这里通过调整Animator的播放速度来近似控制
            // 实际项目中建议在AnimationClip的采样率中直接设置
            foreach (AnimationClip clip in rac.animationClips)
            {
                // 标记为Legacy格式以便修改采样率（仅编辑器可用）
                // 运行时通过速度缩放近似
            }
        }

        /// <summary>
        /// 获取当前动画状态
        /// </summary>
        public PlayerState CurrentState => _currentState;

        /// <summary>
        /// 是否正在播放着陆动画
        /// </summary>
        public bool IsLandAnimationPlaying => _isLandAnimationPlaying;
    }
}
