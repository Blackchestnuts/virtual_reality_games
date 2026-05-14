/// <summary>
/// 像素风全局渲染设置
/// 在游戏启动时自动配置所有像素完美渲染参数
/// 
/// 基于设计文档的5大像素完美策略
/// </summary>

using UnityEngine;

namespace PixelAdventure.Core
{
    [ExecuteInEditMode]
    public class PixelPerfectSettings : MonoBehaviour
    {
        [Header("=== 全局像素完美设置 ===")]
        [Tooltip("全局Pixels Per Unit")]
        [SerializeField] private int globalPixelsPerUnit = 16;
        
        [Tooltip("参考分辨率宽度")]
        [SerializeField] private int referenceWidth = 320;
        
        [Tooltip("参考分辨率高度")]
        [SerializeField] private int referenceHeight = 180;

        [Header("=== 质量设置 ===")]
        [Tooltip("禁用抗锯齿 (策略4)")]
        [SerializeField] private bool disableAntiAliasing = true;
        
        [Tooltip("设置纹理过滤模式为Point (策略3)")]
        [SerializeField] private bool setPointFilterMode = true;
        
        [Tooltip("禁用各向异性过滤")]
        [SerializeField] private bool disableAnisotropicFiltering = true;

        [Header("=== 森林暖阳调色板 ===")]
        [Tooltip("背景色 - 深林暗色 #2D1B2E")]
        [SerializeField] private Color backgroundColor = new Color(0.176f, 0.106f, 0.180f);
        
        [Tooltip("环境光色 - 暖月光 #8B7355")]
        [SerializeField] private Color ambientLightColor = new Color(0.545f, 0.451f, 0.333f);

        private void Awake()
        {
            ApplySettings();
        }

        private void Start()
        {
            ApplySettings();
        }

        /// <summary>
        /// 应用所有像素完美设置
        /// </summary>
        public void ApplySettings()
        {
            // 策略4: 禁用抗锯齿
            if (disableAntiAliasing)
            {
                QualitySettings.antiAliasing = 0;
            }

            // 设置固定帧率
            Application.targetFrameRate = 60;

            // 禁用VSync以配合固定帧率
            QualitySettings.vSyncCount = 0;

            // 禁用各向异性过滤
            if (disableAnisotropicFiltering)
            {
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
            }

            // 设置背景色
            UnityEngine.Camera.main.backgroundColor = backgroundColor;

            // 策略3: 设置纹理过滤模式为Point
            if (setPointFilterMode)
            {
                SetAllTexturesPointFilter();
            }

            // 设置环境光
            RenderSettings.ambientLight = ambientLightColor;

            Debug.Log("[PixelPerfectSettings] 像素完美设置已应用");
        }

        /// <summary>
        /// 策略3: 将所有纹理设置为Point过滤模式
        /// </summary>
        private void SetAllTexturesPointFilter()
        {
#if UNITY_EDITOR
            // 在编辑器中可以通过AssetDatabase遍历
            // 运行时通过找到的所有SpriteRenderer设置
#endif
            SpriteRenderer[] renderers = FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
            foreach (SpriteRenderer renderer in renderers)
            {
                if (renderer.sprite != null && renderer.sprite.texture != null)
                {
                    renderer.sprite.texture.filterMode = FilterMode.Point;
                }
            }
        }
    }
}
