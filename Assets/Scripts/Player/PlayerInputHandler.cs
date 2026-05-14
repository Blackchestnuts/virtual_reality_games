/// <summary>
/// 玩家输入处理器
/// 支持Unity新输入系统，并降级兼容旧输入系统
/// </summary>

using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace PixelAdventure.Player
{
    public class PlayerInputHandler : MonoBehaviour
    {
        [Header("=== 输入设置 ===")]
        [Tooltip("是否使用新输入系统")]
        [SerializeField] private bool useNewInputSystem = true;

        [Tooltip("下落穿越输入（键盘下+跳跃）")]
        [SerializeField] private float dropInputThreshold = 0.5f;

        // 输入状态
        private float _moveInput;
        private bool _jumpPressed;
        private bool _jumpHeld;
        private bool _dropPressed;
        private bool _jumpPressedConsumed;

        // 属性
        public float MoveInput => _moveInput;
        public bool JumpPressed => _jumpPressed && !_jumpPressedConsumed;
        public bool JumpHeld => _jumpHeld;
        public bool DropPressed => _dropPressed;

#if ENABLE_INPUT_SYSTEM
        private InputAction _moveAction;
        private InputAction _jumpAction;
        private InputAction _dropAction;
#endif

        private void Awake()
        {
#if ENABLE_INPUT_SYSTEM
            InitializeNewInputSystem();
#endif
        }

        private void Update()
        {
#if ENABLE_INPUT_SYSTEM
            if (useNewInputSystem)
                ReadNewInputSystem();
            else
                ReadOldInputSystem();
#else
            ReadOldInputSystem();
#endif
        }

#if ENABLE_INPUT_SYSTEM
        private void InitializeNewInputSystem()
        {
            // 创建输入动作
            _moveAction = new InputAction("Move", binding: "<Gamepad>/leftStick/left");
            _moveAction.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/a")
                .With("Positive", "<Keyboard>/d")
                .With("Negative", "<Keyboard>/leftArrow")
                .With("Positive", "<Keyboard>/rightArrow")
                .With("Negative", "<Gamepad>/leftStick/left")
                .With("Positive", "<Gamepad>/leftStick/right");

            _jumpAction = new InputAction("Jump");
            _jumpAction.AddBinding("<Keyboard>/space");
            _jumpAction.AddBinding("<Keyboard>/upArrow");
            _jumpAction.AddBinding("<Keyboard>/w");
            _jumpAction.AddBinding("<Gamepad>/buttonSouth");

            _dropAction = new InputAction("Drop");
            _dropAction.AddBinding("<Keyboard>/s");
            _dropAction.AddBinding("<Keyboard>/downArrow");
            _dropAction.AddBinding("<Gamepad>/leftStick/down");

            _moveAction.Enable();
            _jumpAction.Enable();
            _dropAction.Enable();
        }

        private void ReadNewInputSystem()
        {
            _moveInput = _moveAction.ReadValue<float>();
            
            if (_jumpAction.WasPerformedThisFrame())
            {
                _jumpPressed = true;
                _jumpPressedConsumed = false;
            }
            
            _jumpHeld = _jumpAction.IsPressed();
            _dropPressed = _dropAction.IsPressed() && _dropAction.ReadValue<float>() > dropInputThreshold;
        }
#endif

        private void ReadOldInputSystem()
        {
            _moveInput = Input.GetAxisRaw("Horizontal");

            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            {
                _jumpPressed = true;
                _jumpPressedConsumed = false;
            }

            _jumpHeld = Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W);
            _dropPressed = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        }

        /// <summary>
        /// 消费跳跃按下事件（防止同一帧多次触发）
        /// </summary>
        public void ConsumeJumpPressed()
        {
            _jumpPressedConsumed = true;
            _jumpPressed = false;
        }

        private void OnDisable()
        {
#if ENABLE_INPUT_SYSTEM
            _moveAction?.Disable();
            _jumpAction?.Disable();
            _dropAction?.Disable();
#endif
        }

        private void OnDestroy()
        {
#if ENABLE_INPUT_SYSTEM
            _moveAction?.Dispose();
            _jumpAction?.Dispose();
            _dropAction?.Dispose();
#endif
        }
    }
}
