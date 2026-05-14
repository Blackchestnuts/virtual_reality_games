/// <summary>
/// 玩家控制器 - 核心移动系统
/// 基于"核心体验设计文档"实现，包含5大宽容机制
/// 
/// 宽容机制清单：
/// 1. 土狼时间 (Coyote Time) - 离开平台后仍有短暂跳跃窗口
/// 2. 跳跃缓冲 (Jump Buffer) - 在落地前短暂预输入跳跃
/// 3. 边缘修正 (Corner Correction) - 碰撞头部时自动滑向空隙
/// 4. 头部碰撞校正 (Head Collision Fix) - 防止站立时跳起卡头
/// 5. 单向跳台宽容 (One-way Platform Grace) - 穿越单向平台时的额外宽容
/// </summary>

using UnityEngine;

namespace PixelAdventure.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(PlayerAnimationController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("=== 移动参数 ===")]
        [Tooltip("最大移动速度 (像素/秒)")]
        [SerializeField] private float maxSpeed = 160f;
        
        [Tooltip("加速度 (Ease-Out 非线性)")]
        [SerializeField] private float acceleration = 800f;
        
        [Tooltip("减速度 (Ease-In 非线性)")]
        [SerializeField] private float deceleration = 600f;
        
        [Tooltip("空中移动控制力度 (0-1)")]
        [SerializeField] [Range(0f, 1f)] private float airControlMultiplier = 0.7f;

        [Header("=== 跳跃参数 ===")]
        [Tooltip("跳跃初速度")]
        [SerializeField] private float jumpForce = 320f;
        
        [Tooltip("按下跳跃键时的重力倍率 (更低 = 跳得更高)")]
        [SerializeField] private float jumpGravityMultiplier = 0.6f;
        
        [Tooltip("松开跳跃键时的重力倍率 (更高 = 快速下落)")]
        [SerializeField] private float fallGravityMultiplier = 2.0f;
        
        [Tooltip("最大下落速度")]
        [SerializeField] private float maxFallSpeed = 400f;

        [Header("=== 宽容机制参数 ===")]
        [Tooltip("土狼时间窗口 (秒)")]
        [SerializeField] private float coyoteTimeDuration = 0.1f;
        
        [Tooltip("跳跃缓冲窗口 (秒)")]
        [SerializeField] private float jumpBufferDuration = 0.12f;
        
        [Tooltip("边缘修正检测距离 (像素)")]
        [SerializeField] private float cornerCorrectionDistance = 4f;
        
        [Tooltip("边缘修正检测射线数量")]
        [SerializeField] private int cornerCorrectionRays = 3;
        
        [Tooltip("头部碰撞检测偏移 (像素)")]
        [SerializeField] private float headCollisionOffset = 2f;
        
        [Tooltip("单向跳台穿越宽容时间 (秒)")]
        [SerializeField] private float oneWayPlatformGraceDuration = 0.15f;

        [Header("=== 地面检测 ===")]
        [Tooltip("地面检测射线长度")]
        [SerializeField] private float groundCheckDistance = 2f;
        
        [Tooltip("地面检测偏移 (避免贴边误判)")]
        [SerializeField] private float groundCheckInset = 2f;
        
        [Tooltip("地面层级")]
        [SerializeField] private LayerMask groundLayer;

        [Header("=== 调试 ===")]
        [SerializeField] private bool showDebugGizmos = true;

        // 组件引用
        private Rigidbody2D _rb;
        private BoxCollider2D _collider;
        private PlayerAnimationController _animController;
        private PlayerInputHandler _inputHandler;

        // 状态变量
        private float _coyoteTimeCounter;
        private float _jumpBufferCounter;
        private float _oneWayPlatformGraceCounter;
        private bool _isGrounded;
        private bool _wasGrounded;
        private bool _isJumping;
        private bool _isFalling;
        private bool _jumpHeld;
        private bool _isOnOneWayPlatform;
        private float _horizontalInput;
        private float _defaultGravityScale;

        // 属性
        public bool IsGrounded => _isGrounded;
        public bool IsJumping => _isJumping;
        public bool IsFalling => _isFalling;
        public float HorizontalVelocity => _rb.velocity.x;
        public float VerticalVelocity => _rb.velocity.y;
        public int FacingDirection { get; private set; } = 1;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _collider = GetComponent<BoxCollider2D>();
            _animController = GetComponent<PlayerAnimationController>();
            _inputHandler = GetComponent<PlayerInputHandler>();
        }

        private void Start()
        {
            _defaultGravityScale = _rb.gravityScale;
            FacingDirection = 1;
        }

        private void Update()
        {
            ReadInput();
            UpdateTimers();
            CheckGrounded();
            HandleJumpBuffer();
            UpdateAnimationState();
        }

        private void FixedUpdate()
        {
            HandleHorizontalMovement();
            HandleGravity();
            HandleJump();
            HandleCornerCorrection();
            ClampFallSpeed();
        }

        #region 输入处理

        private void ReadInput()
        {
            if (_inputHandler != null)
            {
                _horizontalInput = _inputHandler.MoveInput;
                
                if (_inputHandler.JumpPressed)
                {
                    _jumpBufferCounter = jumpBufferDuration;
                    _inputHandler.ConsumeJumpPressed();
                }
                
                _jumpHeld = _inputHandler.JumpHeld;
            }
            else
            {
                // 降级到Unity旧输入系统
                _horizontalInput = Input.GetAxisRaw("Horizontal");
                
                if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
                {
                    _jumpBufferCounter = jumpBufferDuration;
                }
                
                _jumpHeld = Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W);
            }
        }

        #endregion

        #region 计时器更新

        private void UpdateTimers()
        {
            // 土狼时间倒计时
            if (_isGrounded)
            {
                _coyoteTimeCounter = coyoteTimeDuration;
            }
            else
            {
                _coyoteTimeCounter -= Time.deltaTime;
            }

            // 跳跃缓冲倒计时
            _jumpBufferCounter -= Time.deltaTime;

            // 单向跳台宽容时间
            _oneWayPlatformGraceCounter -= Time.deltaTime;
        }

        #endregion

        #region 地面检测

        private void CheckGrounded()
        {
            _wasGrounded = _isGrounded;
            
            Vector2 position = transform.position;
            Vector2 size = _collider.size;
            Vector2 offset = _collider.offset;
            
            // 使用两条射线检测地面（左右各一条，避免贴边误判）
            float leftX = position.x + offset.x - size.x / 2f + groundCheckInset;
            float rightX = position.x + offset.x + size.x / 2f - groundCheckInset;
            float startY = position.y + offset.y - size.y / 2f;

            RaycastHit2D leftHit = Physics2D.Raycast(
                new Vector2(leftX, startY),
                Vector2.down,
                groundCheckDistance,
                groundLayer
            );

            RaycastHit2D rightHit = Physics2D.Raycast(
                new Vector2(rightX, startY),
                Vector2.down,
                groundCheckDistance,
                groundLayer
            );

            _isGrounded = leftHit || rightHit;
            _isOnOneWayPlatform = false;

            // 检测是否在单向平台上
            if (_isGrounded)
            {
                if (leftHit && leftHit.collider.CompareTag("OneWayPlatform"))
                    _isOnOneWayPlatform = true;
                if (rightHit && rightHit.collider.CompareTag("OneWayPlatform"))
                    _isOnOneWayPlatform = true;
            }

            // 着陆事件
            if (!_wasGrounded && _isGrounded)
            {
                OnLanded();
            }

            // 离开地面事件
            if (_wasGrounded && !_isGrounded && !_isJumping)
            {
                // 进入土狼时间（不重置跳跃状态）
            }
        }

        private void OnLanded()
        {
            _isJumping = false;
            _isFalling = false;
            _oneWayPlatformGraceCounter = oneWayPlatformGraceDuration;
        }

        #endregion

        #region 水平移动 (Ease-Out 加速 / Ease-In 减速)

        private void HandleHorizontalMovement()
        {
            float targetSpeed = _horizontalInput * maxSpeed;
            float currentSpeed = _rb.velocity.x;
            float speedDiff = targetSpeed - currentSpeed;

            // 根据方向选择加速度或减速度
            float accelRate;
            if (Mathf.Abs(targetSpeed) > 0.01f)
            {
                // 加速阶段 - Ease-Out 非线性曲线
                // 速度越接近目标，加速度越小，实现"起步快，接近慢"
                float t = Mathf.Abs(currentSpeed) / maxSpeed;
                float easeOutFactor = 1f - Mathf.Pow(t, 0.5f); // Ease-Out 曲线
                accelRate = acceleration * easeOutFactor;
                accelRate = Mathf.Max(accelRate, acceleration * 0.3f); // 保证最低加速度
            }
            else
            {
                // 减速阶段 - Ease-In 非线性曲线
                // 速度越小，减速度越大，实现"开始慢刹，最后快停"
                float t = Mathf.Abs(currentSpeed) / maxSpeed;
                float easeInFactor = Mathf.Pow(1f - t, 0.5f); // Ease-In 曲线
                accelRate = deceleration * easeInFactor;
                accelRate = Mathf.Max(accelRate, deceleration * 0.5f); // 保证最低减速度
            }

            // 空中控制力度降低
            if (!_isGrounded)
            {
                accelRate *= airControlMultiplier;
            }

            // 应用力
            float force = speedDiff * accelRate / maxSpeed;
            _rb.AddForce(Vector2.right * force, ForceMode2D.Force);

            // 更新朝向
            if (Mathf.Abs(_horizontalInput) > 0.01f)
            {
                FacingDirection = (int)Mathf.Sign(_horizontalInput);
            }
        }

        #endregion

        #region 重力系统 (可变跳跃高度)

        private void HandleGravity()
        {
            if (_rb.velocity.y < 0)
            {
                // 下落阶段 - 更高重力，快速下落
                _rb.gravityScale = _defaultGravityScale * fallGravityMultiplier;
                _isFalling = true;
            }
            else if (_rb.velocity.y > 0 && !_jumpHeld)
            {
                // 松开跳跃键 - 更高重力，实现短跳
                _rb.gravityScale = _defaultGravityScale * fallGravityMultiplier;
            }
            else if (_rb.velocity.y > 0 && _jumpHeld)
            {
                // 按住跳跃键 - 更低重力，实现高跳
                _rb.gravityScale = _defaultGravityScale * jumpGravityMultiplier;
            }
            else
            {
                _rb.gravityScale = _defaultGravityScale;
            }
        }

        private void ClampFallSpeed()
        {
            if (_rb.velocity.y < -maxFallSpeed)
            {
                _rb.velocity = new Vector2(_rb.velocity.x, -maxFallSpeed);
            }
        }

        #endregion

        #region 跳跃系统 (含宽容机制)

        private void HandleJumpBuffer()
        {
            // 跳跃缓冲：在落地前短暂预输入跳跃
            if (_jumpBufferCounter > 0f)
            {
                // 检查是否可以跳跃（在地面或有土狼时间）
                if (_isGrounded || _coyoteTimeCounter > 0f)
                {
                    ExecuteJump();
                    _jumpBufferCounter = 0f;
                }
            }
        }

        private void HandleJump()
        {
            // 头部碰撞校正：检测头顶是否有碰撞
            if (_isJumping && _rb.velocity.y > 0)
            {
                HeadCollisionFix();
            }
        }

        private void ExecuteJump()
        {
            _isJumping = true;
            _isFalling = false;
            _coyoteTimeCounter = 0f;

            // 设置跳跃初速度
            _rb.velocity = new Vector2(_rb.velocity.x, jumpForce);
        }

        /// <summary>
        /// 从单向平台下落
        /// </summary>
        public void DropThroughOneWayPlatform()
        {
            if (_isOnOneWayPlatform || _oneWayPlatformGraceCounter > 0f)
            {
                // 暂时禁用与单向平台的碰撞
                StartCoroutine(DisableOneWayPlatformCollision());
            }
        }

        private System.Collections.IEnumerator DisableOneWayPlatformCollision()
        {
            // 查找所有单向平台并暂时忽略碰撞
            GameObject[] platforms = GameObject.FindGameObjectsWithTag("OneWayPlatform");
            foreach (GameObject platform in platforms)
            {
                Collider2D platformCollider = platform.GetComponent<Collider2D>();
                if (platformCollider != null)
                {
                    Physics2D.IgnoreCollision(_collider, platformCollider, true);
                }
            }

            yield return new WaitForSeconds(0.3f);

            foreach (GameObject platform in platforms)
            {
                Collider2D platformCollider = platform.GetComponent<Collider2D>();
                if (platformCollider != null)
                {
                    Physics2D.IgnoreCollision(_collider, platformCollider, false);
                }
            }
        }

        #endregion

        #region 边缘修正 (Corner Correction)

        /// <summary>
        /// 边缘修正：当玩家跳跃碰头时，如果只有一侧有碰撞，
        /// 自动将玩家位置微调到空隙处，避免"差一个像素就过不去"的挫败感
        /// </summary>
        private void HandleCornerCorrection()
        {
            // 仅在上升阶段且碰头时检测
            if (_rb.velocity.y <= 0f) return;

            Vector2 position = transform.position;
            Vector2 size = _collider.size;
            Vector2 offset = _collider.offset;

            float headY = position.y + offset.y + size.y / 2f;
            float centerX = position.x + offset.x;

            // 检测头部是否有碰撞
            RaycastHit2D headHit = Physics2D.Raycast(
                new Vector2(centerX, headY),
                Vector2.up,
                0.1f,
                groundLayer
            );

            if (!headHit) return;

            // 尝试向左或向右修正
            for (int i = 1; i <= cornerCorrectionRays; i++)
            {
                float offsetDist = i * (cornerCorrectionDistance / cornerCorrectionRays);

                // 检测右侧是否有空隙
                RaycastHit2D rightCheck = Physics2D.Raycast(
                    new Vector2(centerX + offsetDist, headY - headCollisionOffset),
                    Vector2.up,
                    cornerCorrectionDistance,
                    groundLayer
                );

                // 检测左侧是否有空隙
                RaycastHit2D leftCheck = Physics2D.Raycast(
                    new Vector2(centerX - offsetDist, headY - headCollisionOffset),
                    Vector2.up,
                    cornerCorrectionDistance,
                    groundLayer
                );

                // 优先修正到有移动意图的方向
                if (_horizontalInput > 0 && !rightCheck)
                {
                    transform.position = new Vector3(
                        position.x + offsetDist,
                        position.y,
                        position.z
                    );
                    return;
                }
                else if (_horizontalInput < 0 && !leftCheck)
                {
                    transform.position = new Vector3(
                        position.x - offsetDist,
                        position.y,
                        position.z
                    );
                    return;
                }

                // 如果没有方向输入，修正到任意空隙
                if (!rightCheck)
                {
                    transform.position = new Vector3(
                        position.x + offsetDist,
                        position.y,
                        position.z
                    );
                    return;
                }
                else if (!leftCheck)
                {
                    transform.position = new Vector3(
                        position.x - offsetDist,
                        position.y,
                        position.z
                    );
                    return;
                }
            }
        }

        #endregion

        #region 头部碰撞校正 (Head Collision Fix)

        /// <summary>
        /// 头部碰撞校正：当玩家站立时头顶有碰撞体，
        /// 如果尝试跳跃，会先检测是否有空间，
        /// 如果空间不足，则不会执行跳跃，避免卡头
        /// </summary>
        private void HeadCollisionFix()
        {
            Vector2 position = transform.position;
            Vector2 size = _collider.size;
            Vector2 offset = _collider.offset;

            float headY = position.y + offset.y + size.y / 2f;
            float centerX = position.x + offset.x;

            // 三条射线检测头部空间
            float leftX = centerX - size.x / 2f + 2f;
            float rightX = centerX + size.x / 2f - 2f;

            RaycastHit2D centerHit = Physics2D.Raycast(
                new Vector2(centerX, headY),
                Vector2.up,
                headCollisionOffset,
                groundLayer
            );

            RaycastHit2D leftHit = Physics2D.Raycast(
                new Vector2(leftX, headY),
                Vector2.up,
                headCollisionOffset,
                groundLayer
            );

            RaycastHit2D rightHit = Physics2D.Raycast(
                new Vector2(rightX, headY),
                Vector2.up,
                headCollisionOffset,
                groundLayer
            );

            // 如果头部有碰撞且速度向上，轻微修正速度
            if (centerHit || leftHit || rightHit)
            {
                if (_rb.velocity.y > 0f && _rb.velocity.y < jumpForce * 0.3f)
                {
                    _rb.velocity = new Vector2(_rb.velocity.x, 0f);
                }
            }
        }

        #endregion

        #region 动画状态更新

        private void UpdateAnimationState()
        {
            if (_animController == null) return;

            PlayerState state;

            if (_isGrounded)
            {
                if (Mathf.Abs(_horizontalInput) > 0.01f)
                    state = PlayerState.Run;
                else
                    state = PlayerState.Idle;
            }
            else
            {
                if (_rb.velocity.y > 0.1f)
                    state = PlayerState.Jump;
                else
                    state = PlayerState.Fall;
            }

            _animController.UpdateState(state, FacingDirection);
        }

        #endregion

        #region 调试绘制

        private void OnDrawGizmos()
        {
            if (!showDebugGizmos) return;

            Vector2 position = transform.position;
            Vector2 size = _collider != null ? _collider.size : Vector2.one;
            Vector2 offset = _collider != null ? _collider.offset : Vector2.zero;

            // 地面检测射线
            float leftX = position.x + offset.x - size.x / 2f + groundCheckInset;
            float rightX = position.x + offset.x + size.x / 2f - groundCheckInset;
            float startY = position.y + offset.y - size.y / 2f;

            Gizmos.color = _isGrounded ? Color.green : Color.red;
            Gizmos.DrawLine(new Vector2(leftX, startY), new Vector2(leftX, startY - groundCheckDistance));
            Gizmos.DrawLine(new Vector2(rightX, startY), new Vector2(rightX, startY - groundCheckDistance));

            // 土狼时间指示器
            if (_coyoteTimeCounter > 0f && !_isGrounded)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(position, 0.3f);
            }

            // 跳跃缓冲指示器
            if (_jumpBufferCounter > 0f)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(position + Vector2.up * 0.5f, 0.2f);
            }
        }

        #endregion

        #region 外部接口

        /// <summary>
        /// 施加外部力（如弹簧、风场等）
        /// </summary>
        public void ApplyExternalForce(Vector2 force)
        {
            _rb.AddForce(force, ForceMode2D.Impulse);
        }

        /// <summary>
        /// 设置速度（如传送带等）
        /// </summary>
        public void SetVelocity(Vector2 velocity)
        {
            _rb.velocity = velocity;
        }

        /// <summary>
        /// 立即将玩家传送到指定位置
        /// </summary>
        public void TeleportTo(Vector2 position)
        {
            transform.position = position;
            _rb.velocity = Vector2.zero;
        }

        /// <summary>
        /// 重置玩家状态（如重生等）
        /// </summary>
        public void ResetState()
        {
            _rb.velocity = Vector2.zero;
            _isJumping = false;
            _isFalling = false;
            _coyoteTimeCounter = 0f;
            _jumpBufferCounter = 0f;
            _oneWayPlatformGraceCounter = 0f;
        }

        #endregion
    }
}
