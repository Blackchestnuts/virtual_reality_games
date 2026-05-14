/// <summary>
/// 粒子效果控制器
/// 用于像素风格的粒子效果管理
/// 支持跳跃灰尘、着陆扬尘、收集特效等
/// </summary>

using UnityEngine;

namespace PixelAdventure.Core
{
    public class PixelParticleSystem : MonoBehaviour
    {
        [Header("=== 粒子设置 ===")]
        [Tooltip("粒子精灵")]
        [SerializeField] private Sprite particleSprite;
        
        [Tooltip("粒子颜色")]
        [SerializeField] private Color particleColor = Color.white;
        
        [Tooltip("一次发射的粒子数量")]
        [SerializeField] private int emitCount = 8;
        
        [Tooltip("粒子初始速度")]
        [SerializeField] private float initialSpeed = 3f;
        
        [Tooltip("粒子扩散角度")]
        [SerializeField] [Range(0f, 360f)] private float spreadAngle = 180f;
        
        [Tooltip("粒子生命时间")]
        [SerializeField] private float lifetime = 0.5f;
        
        [Tooltip("粒子大小 (像素单位)")]
        [SerializeField] private float particleSize = 0.125f; // 2px / 16 PPU
        
        [Tooltip("重力影响")]
        [SerializeField] private float gravity = -9.81f;

        private GameObject _particlePoolParent;
        private const string POOL_NAME = "ParticlePool";

        /// <summary>
        /// 在指定位置发射粒子
        /// </summary>
        public void Emit(Vector2 position)
        {
            EnsurePoolParent();

            float halfAngle = spreadAngle / 2f;

            for (int i = 0; i < emitCount; i++)
            {
                GameObject particleObj = new GameObject("Particle");
                particleObj.transform.SetParent(_particlePoolParent.transform);
                particleObj.transform.position = position;

                SpriteRenderer sr = particleObj.AddComponent<SpriteRenderer>();
                if (particleSprite != null)
                    sr.sprite = particleSprite;
                sr.color = particleColor;
                sr.sortingLayerName = "Foreground";
                sr.filterMode = FilterMode.Point;

                particleObj.transform.localScale = Vector3.one * particleSize;

                // 随机方向
                float angle = Random.Range(-halfAngle, halfAngle);
                if (spreadAngle <= 180f)
                    angle += 90f; // 默认向上扩散
                Vector2 velocity = new Vector2(
                    Mathf.Cos(angle * Mathf.Deg2Rad) * initialSpeed * Random.Range(0.5f, 1f),
                    Mathf.Sin(angle * Mathf.Deg2Rad) * initialSpeed * Random.Range(0.5f, 1f)
                );

                PixelParticle particle = particleObj.AddComponent<PixelParticle>();
                particle.Initialize(velocity, lifetime, gravity);

                Destroy(particleObj, lifetime + 0.1f);
            }
        }

        /// <summary>
        /// 发射着陆灰尘
        /// </summary>
        public void EmitLandingDust(Vector2 position)
        {
            particleColor = new Color(0.7f, 0.6f, 0.4f, 0.8f);
            spreadAngle = 120f;
            initialSpeed = 2f;
            emitCount = 5;
            Emit(position);
        }

        /// <summary>
        /// 发射跳跃灰尘
        /// </summary>
        public void EmitJumpDust(Vector2 position)
        {
            particleColor = new Color(0.8f, 0.7f, 0.5f, 0.6f);
            spreadAngle = 90f;
            initialSpeed = 1.5f;
            emitCount = 3;
            Emit(position);
        }

        /// <summary>
        /// 发射收集特效
        /// </summary>
        public void EmitCollectEffect(Vector2 position, Color color)
        {
            particleColor = color;
            spreadAngle = 360f;
            initialSpeed = 4f;
            emitCount = 12;
            lifetime = 0.4f;
            Emit(position);
        }

        private void EnsurePoolParent()
        {
            if (_particlePoolParent == null)
            {
                _particlePoolParent = GameObject.Find(POOL_NAME);
                if (_particlePoolParent == null)
                {
                    _particlePoolParent = new GameObject(POOL_NAME);
                }
            }
        }
    }

    /// <summary>
    /// 单个像素粒子
    /// </summary>
    public class PixelParticle : MonoBehaviour
    {
        private Vector2 _velocity;
        private float _lifetime;
        private float _gravity;
        private float _elapsed;
        private SpriteRenderer _spriteRenderer;

        public void Initialize(Vector2 velocity, float lifetime, float gravity)
        {
            _velocity = velocity;
            _lifetime = lifetime;
            _gravity = gravity;
            _elapsed = 0f;
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;

            // 应用速度
            transform.position += (Vector3)_velocity * Time.deltaTime;

            // 应用重力
            _velocity.y += _gravity * Time.deltaTime;

            // 淡出
            if (_spriteRenderer != null)
            {
                Color c = _spriteRenderer.color;
                c.a = 1f - (_elapsed / _lifetime);
                _spriteRenderer.color = c;
            }

            // 缩小
            float scale = 1f - (_elapsed / _lifetime) * 0.5f;
            transform.localScale = Vector3.one * scale;
        }
    }
}
