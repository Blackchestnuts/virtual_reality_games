/// <summary>
/// 视差背景控制器
/// 实现多层背景以不同速度滚动，营造深度感
/// 符合"森林暖阳"风格的5层色彩层次
/// </summary>

using UnityEngine;

namespace PixelAdventure.Core
{
    public class ParallaxBackground : MonoBehaviour
    {
        [System.Serializable]
        public class ParallaxLayer
        {
            [Tooltip("背景层精灵渲染器")]
            public SpriteRenderer renderer;
            
            [Tooltip("视差速度 (0=远背景不移动, 1=与前景同步)")]
            [Range(0f, 1f)]
            public float parallaxSpeed;
            
            [Tooltip("水平重复次数")]
            public int repeatCount = 3;
            
            [Tooltip("是否垂直视差")]
            public bool verticalParallax = false;
            
            [Tooltip("垂直视差速度")]
            [Range(-1f, 1f)]
            public float verticalSpeed = 0f;
        }

        [Header("=== 视差设置 ===")]
        [Tooltip("摄像机引用")]
        [SerializeField] private Transform cameraTransform;
        
        [Tooltip("视差层列表 (从远到近排列)")]
        [SerializeField] private ParallaxLayer[] layers;

        [Header("=== 森林暖阳调色板 ===")]
        [Tooltip("第1层 - 远山 #3D2B3D (深紫灰)")]
        [SerializeField] private Color layer1Color = new Color(0.239f, 0.169f, 0.239f);
        
        [Tooltip("第2层 - 中远树 #4A5C3A (暗绿)")]
        [SerializeField] private Color layer2Color = new Color(0.290f, 0.361f, 0.227f);
        
        [Tooltip("第3层 - 中景树 #5B7A3E (中绿)")]
        [SerializeField] private Color layer3Color = new Color(0.357f, 0.478f, 0.243f);
        
        [Tooltip("第4层 - 近景灌木 #7A8B55 (亮绿)")]
        [SerializeField] private Color layer4Color = new Color(0.478f, 0.545f, 0.333f);
        
        [Tooltip("第5层 - 地面前景 #6B4226 (深棕)")]
        [SerializeField] private Color layer5Color = new Color(0.420f, 0.259f, 0.149f);

        private Vector3 _previousCameraPosition;
        private float[] _layerWidths;

        private void Start()
        {
            if (cameraTransform == null)
            {
                cameraTransform = UnityEngine.Camera.main.transform;
            }

            _previousCameraPosition = cameraTransform.position;

            // 计算每层宽度
            _layerWidths = new float[layers.Length];
            for (int i = 0; i < layers.Length; i++)
            {
                if (layers[i].renderer != null && layers[i].renderer.sprite != null)
                {
                    _layerWidths[i] = layers[i].renderer.sprite.bounds.size.x;
                }
                else
                {
                    _layerWidths[i] = 10f; // 默认宽度
                }
            }

            ApplyColorPalette();
        }

        private void LateUpdate()
        {
            if (cameraTransform == null) return;

            Vector3 deltaMovement = cameraTransform.position - _previousCameraPosition;

            for (int i = 0; i < layers.Length; i++)
            {
                if (layers[i].renderer == null) continue;

                Vector3 layerPos = layers[i].renderer.transform.position;

                // 水平视差
                layerPos.x += deltaMovement.x * layers[i].parallaxSpeed;

                // 垂直视差
                if (layers[i].verticalParallax)
                {
                    layerPos.y += deltaMovement.y * layers[i].verticalSpeed;
                }

                layers[i].renderer.transform.position = layerPos;

                // 循环滚动
                float width = _layerWidths[i];
                if (Mathf.Abs(cameraTransform.position.x - layers[i].renderer.transform.position.x) >= width)
                {
                    float offset = (cameraTransform.position.x - layers[i].renderer.transform.position.x) % width;
                    layers[i].renderer.transform.position = new Vector3(
                        cameraTransform.position.x + offset,
                        layers[i].renderer.transform.position.y,
                        layers[i].renderer.transform.position.z
                    );
                }
            }

            _previousCameraPosition = cameraTransform.position;
        }

        /// <summary>
        /// 应用森林暖阳调色板
        /// </summary>
        private void ApplyColorPalette()
        {
            Color[] palette = { layer1Color, layer2Color, layer3Color, layer4Color, layer5Color };

            for (int i = 0; i < layers.Length && i < palette.Length; i++)
            {
                if (layers[i].renderer != null)
                {
                    layers[i].renderer.color = palette[i];
                }
            }
        }
    }
}
