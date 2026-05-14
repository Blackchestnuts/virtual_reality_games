/// <summary>
/// 像素完美摄像机
/// 基于"核心体验设计文档"的5大像素完美策略实现
/// 
/// 5大策略：
/// 1. 像素单位对齐 - 所有精灵对齐到整数像素网格
/// 2. 摄像机取整 - 摄像机位置取整到最近像素
/// 3. Point过滤模式 - 纹理使用Point(最近邻)过滤
/// 4. 禁用抗锯齿 - 不使用MSAA等抗锯齿
/// 5. 固定缩放倍率 - 摄像机使用整数缩放
/// </summary>

using UnityEngine;

namespace PixelAdventure.Camera
{
    [ExecuteInEditMode]
    [RequireComponent(typeof(UnityEngine.Camera))]
    public class PixelPerfectCamera : MonoBehaviour
    {
        [Header("=== 像素完美设置 ===")]
        [Tooltip("参考分辨率宽度 (像素)")]
        [SerializeField] private int referenceWidth = 320;
        
        [Tooltip("参考分辨率高度 (像素)")]
        [SerializeField] private int referenceHeight = 180;
        
        [Tooltip("精灵的Pixels Per Unit")]
        [SerializeField] private int pixelsPerUnit = 16;
        
        [Tooltip("是否自动计算缩放")]
        [SerializeField] private bool autoCalculateScale = true;
        
        [Tooltip("手动缩放倍率 (autoCalculateScale=false时使用)")]
        [SerializeField] private int manualScaleFactor = 2;

        [Header("=== 摄像机跟踪 ===")]
        [Tooltip("跟踪目标")]
        [SerializeField] private Transform target;
        
        [Tooltip("跟踪平滑度 (0=无平滑, 1=极平滑)")]
        [SerializeField] [Range(0f, 1f)] private float smoothing = 0.1f;
        
        [Tooltip("跟踪偏移")]
        [SerializeField] private Vector2 trackOffset = new Vector2(0f, 1f);
        
        [Tooltip("是否启用横向超前视野")]
        [SerializeField] private bool enableLookAhead = true;
        
        [Tooltip("超前视野距离 (像素)")]
        [SerializeField] private float lookAheadDistance = 16f;
        
        [Tooltip("超前视野平滑度")]
        [SerializeField] [Range(0f, 1f)] private float lookAheadSmoothing = 0.1f;

        [Header("=== 边界限制 ===")]
        [Tooltip("是否启用边界限制")]
        [SerializeField] private bool useBounds = false;
        
        [Tooltip("左边界")]
        [SerializeField] private float boundLeft;
        
        [Tooltip("右边界")]
        [SerializeField] private float boundRight;
        
        [Tooltip("下边界")]
        [SerializeField] private float boundBottom;
        
        [Tooltip("上边界")]
        [SerializeField] private float boundTop;

        [Header("=== 屏幕震动 ===")]
        [Tooltip("震动衰减速度")]
        [SerializeField] private float shakeDecaySpeed = 5f;

        private UnityEngine.Camera _camera;
        private float _currentScaleFactor;
        private Vector3 _velocity;
        private float _lookAheadDirection;
        private float _currentLookAhead;
        private Vector3 _shakeOffset;
        private float _shakeIntensity;

        private void Awake()
        {
            _camera = GetComponent<UnityEngine.Camera>();
        }

        private void Start()
        {
            UpdateCameraSize();
            
            if (target == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    target = player.transform;
            }
        }

        private void LateUpdate()
        {
            UpdateCameraSize();
            
            if (target == null) return;

            // 计算目标位置
            Vector3 targetPosition = target.position + (Vector3)trackOffset;

            // 超前视野
            if (enableLookAhead)
            {
                float targetDir = target.localScale.x > 0 ? 1f : -1f;
                if (Mathf.Approximately(_lookAheadDirection, targetDir) == false)
                {
                    _lookAheadDirection = targetDir;
                }
                _currentLookAhead = Mathf.Lerp(
                    _currentLookAhead,
                    _lookAheadDirection * lookAheadDistance / pixelsPerUnit,
                    1f - lookAheadSmoothing
                );
                targetPosition.x += _currentLookAhead;
            }

            // 平滑跟踪
            Vector3 newPosition = Vector3.SmoothDamp(
                transform.position,
                targetPosition,
                ref _velocity,
                smoothing
            );

            // 屏幕震动
            if (_shakeIntensity > 0f)
            {
                _shakeOffset = Random.insideUnitCircle * _shakeIntensity;
                _shakeIntensity = Mathf.Lerp(_shakeIntensity, 0f, shakeDecaySpeed * Time.deltaTime);
                if (_shakeIntensity < 0.01f) _shakeIntensity = 0f;
            }
            else
            {
                _shakeOffset = Vector3.zero;
            }

            newPosition += _shakeOffset;

            // 边界限制
            if (useBounds)
            {
                float camHalfWidth = _camera.orthographicSize * _camera.aspect;
                float camHalfHeight = _camera.orthographicSize;

                newPosition.x = Mathf.Clamp(newPosition.x, boundLeft + camHalfWidth, boundRight - camHalfWidth);
                newPosition.y = Mathf.Clamp(newPosition.y, boundBottom + camHalfHeight, boundTop - camHalfHeight);
            }

            // 策略2: 摄像机取整 - 将位置对齐到像素网格
            float pixelSize = 1f / (_currentScaleFactor * pixelsPerUnit);
            newPosition.x = Mathf.Round(newPosition.x / pixelSize) * pixelSize;
            newPosition.y = Mathf.Round(newPosition.y / pixelSize) * pixelSize;

            newPosition.z = transform.position.z;
            transform.position = newPosition;
        }

        /// <summary>
        /// 策略5: 固定缩放倍率 - 根据屏幕尺寸计算最佳整数缩放
        /// </summary>
        private void UpdateCameraSize()
        {
            if (_camera == null) return;

            if (autoCalculateScale)
            {
                // 计算当前屏幕分辨率下最大的整数缩放倍率
                int scaleX = Screen.width / referenceWidth;
                int scaleY = Screen.height / referenceHeight;
                _currentScaleFactor = Mathf.Max(1, Mathf.Min(scaleX, scaleY));
            }
            else
            {
                _currentScaleFactor = manualScaleFactor;
            }

            // 设置正交摄像机大小
            // orthographicSize = 屏幕高度 / (2 * pixelsPerUnit * scaleFactor)
            float targetOrthoSize = (float)Screen.height / (2f * pixelsPerUnit * _currentScaleFactor);
            _camera.orthographicSize = targetOrthoSize;
        }

        /// <summary>
        /// 触发屏幕震动
        /// </summary>
        /// <param name="intensity">震动强度</param>
        public void Shake(float intensity)
        {
            _shakeIntensity = intensity;
        }

        /// <summary>
        /// 设置跟踪目标
        /// </summary>
        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        /// <summary>
        /// 设置边界
        /// </summary>
        public void SetBounds(float left, float right, float bottom, float top)
        {
            boundLeft = left;
            boundRight = right;
            boundBottom = bottom;
            boundTop = top;
            useBounds = true;
        }

        /// <summary>
        /// 获取当前缩放倍率
        /// </summary>
        public float CurrentScaleFactor => _currentScaleFactor;
    }
}
