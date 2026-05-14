/// <summary>
/// 像素完美精灵渲染器
/// 自动设置精灵的渲染属性，确保像素完美效果
/// 
/// 基于设计文档的策略3和策略4：
/// - Point过滤模式
/// - 禁用抗锯齿
/// </summary>

using UnityEngine;

namespace PixelAdventure.Core
{
    [ExecuteInEditMode]
    [RequireComponent(typeof(SpriteRenderer))]
    public class PixelPerfectSprite : MonoBehaviour
    {
        [Header("=== 像素完美设置 ===")]
        [Tooltip("精灵的Pixels Per Unit")]
        [SerializeField] private int pixelsPerUnit = 16;
        
        [Tooltip("是否在Start时自动设置纹理过滤模式")]
        [SerializeField] private bool autoSetFilterMode = true;
        
        [Tooltip("是否对齐到像素网格")]
        [SerializeField] private bool snapToPixelGrid = true;

        private SpriteRenderer _spriteRenderer;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            if (autoSetFilterMode)
            {
                SetPixelPerfectFilter();
            }
        }

        private void LateUpdate()
        {
            if (snapToPixelGrid)
            {
                SnapToPixelGrid();
            }
        }

        /// <summary>
        /// 策略3: 设置Point(最近邻)过滤模式
        /// </summary>
        private void SetPixelPerfectFilter()
        {
            if (_spriteRenderer == null || _spriteRenderer.sprite == null) return;

            Texture2D texture = _spriteRenderer.sprite.texture;
            if (texture != null)
            {
                texture.filterMode = FilterMode.Point;
            }
        }

        /// <summary>
        /// 策略1: 对齐到像素网格
        /// 将位置取整到最近的像素单位
        /// </summary>
        private void SnapToPixelGrid()
        {
            Vector3 position = transform.position;
            float pixelSize = 1f / pixelsPerUnit;
            
            position.x = Mathf.Round(position.x / pixelSize) * pixelSize;
            position.y = Mathf.Round(position.y / pixelSize) * pixelSize;
            
            transform.position = position;
        }
    }
}
