/// <summary>
/// 检查点控制器
/// 玩家触碰后更新重生位置
/// </summary>

using UnityEngine;

namespace PixelAdventure.Game
{
    public class Checkpoint : MonoBehaviour
    {
        [Header("=== 检查点设置 ===")]
        [Tooltip("检查点编号")]
        [SerializeField] private int checkpointID;
        
        [Tooltip("是否已被激活")]
        [SerializeField] private bool isActivated = false;
        
        [Tooltip("激活后的视觉效果颜色")]
        [SerializeField] private Color activatedColor = Color.green;
        
        [Tooltip("激活前的视觉效果颜色")]
        [SerializeField] private Color deactivatedColor = Color.gray;

        [Header("=== 动画 ===")]
        [Tooltip("激活动画名称")]
        [SerializeField] private string activateAnimationName = "Activate";
        
        [Tooltip("待机动画名称")]
        [SerializeField] private string idleAnimationName = "Idle";

        private SpriteRenderer _spriteRenderer;
        private Animator _animator;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _animator = GetComponent<Animator>();
        }

        private void Start()
        {
            UpdateVisuals();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player") && !isActivated)
            {
                Activate();
            }
        }

        /// <summary>
        /// 激活检查点
        /// </summary>
        private void Activate()
        {
            isActivated = true;
            
            // 更新GameManager的重生点
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetCheckpoint(transform.position);
            }

            // 播放激活动画
            if (_animator != null)
            {
                _animator.Play(activateAnimationName);
            }

            UpdateVisuals();
        }

        /// <summary>
        /// 更新视觉效果
        /// </summary>
        private void UpdateVisuals()
        {
            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = isActivated ? activatedColor : deactivatedColor;
            }
        }

        /// <summary>
        /// 重置检查点（如关卡重启时）
        /// </summary>
        public void ResetCheckpoint()
        {
            isActivated = false;
            UpdateVisuals();
            
            if (_animator != null)
            {
                _animator.Play(idleAnimationName);
            }
        }
    }
}
