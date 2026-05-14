/// <summary>
/// 单向跳台控制器
/// 基于"核心体验设计文档"的第5大宽容机制实现
/// 
/// 特性：
/// - 玩家可以从下方穿越平台
/// - 可以通过按下+跳跃键从上方穿越下落
/// - 包含着陆宽容时间
/// </summary>

using UnityEngine;

namespace PixelAdventure.Platform
{
    [RequireComponent(typeof(Collider2D))]
    public class OneWayPlatform : MonoBehaviour
    {
        [Header("=== 单向跳台设置 ===")]
        [Tooltip("平台宽度 (像素单位)")]
        [SerializeField] private float platformWidth = 32f;
        
        [Tooltip("平台厚度 (像素单位)")]
        [SerializeField] private float platformThickness = 4f;
        
        [Tooltip("是否可以穿越下落")]
        [SerializeField] private bool allowDropThrough = true;
        
        [Tooltip("穿越后碰撞恢复时间")]
        [SerializeField] private float dropThroughDuration = 0.3f;

        private Collider2D _platformCollider;
        private Collider2D[] _playerColliders;

        private void Awake()
        {
            _platformCollider = GetComponent<Collider2D>();
            
            // 确保触发器设置正确
            _platformCollider.isTrigger = false;

            // 确保标签正确
            if (!gameObject.CompareTag("OneWayPlatform"))
            {
                gameObject.tag = "OneWayPlatform";
            }
        }

        private void Start()
        {
            // 查找玩家碰撞器
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                _playerColliders = player.GetComponents<Collider2D>();
            }

            // 设置平台为单向碰撞
            SetupOneWayCollision();
        }

        /// <summary>
        /// 设置单向碰撞
        /// 通过PlatformEffector2D实现标准的单向平台行为
        /// </summary>
        private void SetupOneWayCollision()
        {
            PlatformEffector2D effector = GetComponent<PlatformEffector2D>();
            if (effector == null)
            {
                effector = gameObject.AddComponent<PlatformEffector2D>();
            }

            effector.useOneWay = true;
            effector.oneWayCollision = true;
            effector.surfaceArc = 180f;
            effector.useOneWayGrouping = false;
            
            // 设置Rigidbody2D为静态
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody2D>();
            }
            rb.bodyType = RigidbodyType2D.Static;
        }

        /// <summary>
        /// 让玩家穿越此平台下落
        /// </summary>
        public void DropPlayerThrough()
        {
            if (!allowDropThrough) return;
            
            Player.PlayerController playerCtrl = FindFirstObjectByType<Player.PlayerController>();
            if (playerCtrl != null)
            {
                playerCtrl.DropThroughOneWayPlatform();
            }
        }
    }
}
