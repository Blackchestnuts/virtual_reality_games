/// <summary>
/// 可收集物控制器
/// 处理金币、道具等可收集物品
/// </summary>

using UnityEngine;

namespace PixelAdventure.Game
{
    public enum CollectibleType
    {
        Coin,
        HealthPotion,
        Key,
        Gem,
        PowerUp
    }

    public class Collectible : MonoBehaviour
    {
        [Header("=== 收集物设置 ===")]
        [Tooltip("收集物类型")]
        [SerializeField] private CollectibleType collectibleType = CollectibleType.Coin;
        
        [Tooltip("分值")]
        [SerializeField] private int scoreValue = 100;
        
        [Tooltip("治疗量 (仅HealthPotion)")]
        [SerializeField] private int healAmount = 1;

        [Header("=== 动画 ===")]
        [Tooltip("悬浮动画幅度")]
        [SerializeField] private float floatAmplitude = 2f;
        
        [Tooltip("悬浮动画速度")]
        [SerializeField] private float floatSpeed = 2f;
        
        [Tooltip("收集动画持续时间")]
        [SerializeField] private float collectAnimationDuration = 0.3f;

        [Header("=== 音效 ===")]
        [Tooltip("收集音效")]
        [SerializeField] private AudioClip collectSound;
        
        [Tooltip("音量")]
        [SerializeField] [Range(0f, 1f)] private float volume = 0.5f;

        private Vector3 _startPosition;
        private bool _isCollected;
        private SpriteRenderer _spriteRenderer;
        private Animator _animator;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _animator = GetComponent<Animator>();
            _startPosition = transform.position;
        }

        private void Update()
        {
            if (!_isCollected)
            {
                // 悬浮动画
                float yOffset = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude / 16f;
                transform.position = _startPosition + new Vector3(0f, yOffset, 0f);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player") && !_isCollected)
            {
                Collect();
            }
        }

        /// <summary>
        /// 收集物品
        /// </summary>
        private void Collect()
        {
            _isCollected = true;

            // 播放收集音效
            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(collectSound, transform.position, volume);
            }

            // 播放收集动画
            if (_animator != null)
            {
                _animator.SetTrigger("Collect");
            }

            // 应用收集效果
            ApplyEffect();

            // 延迟销毁（等待动画播放）
            Destroy(gameObject, collectAnimationDuration);
        }

        /// <summary>
        /// 应用收集效果
        /// </summary>
        private void ApplyEffect()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null) return;

            switch (collectibleType)
            {
                case CollectibleType.Coin:
                    gm.AddCoin();
                    gm.AddScore(scoreValue);
                    break;
                case CollectibleType.HealthPotion:
                    gm.Heal(healAmount);
                    gm.AddScore(scoreValue);
                    break;
                case CollectibleType.Key:
                    gm.AddScore(scoreValue);
                    // 可以添加钥匙收集逻辑
                    break;
                case CollectibleType.Gem:
                    gm.AddScore(scoreValue);
                    break;
                case CollectibleType.PowerUp:
                    gm.AddScore(scoreValue);
                    // 可以添加能力提升逻辑
                    break;
            }
        }
    }
}
