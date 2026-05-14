/// <summary>
/// 关卡终点控制器
/// 玩家到达终点后触发关卡完成事件
/// </summary>

using UnityEngine;

namespace PixelAdventure.Game
{
    public class LevelExit : MonoBehaviour
    {
        [Header("=== 终点设置 ===")]
        [Tooltip("是否需要钥匙才能通过")]
        [SerializeField] private bool requireKey = false;
        
        [Tooltip("通过后的延迟时间 (秒)")]
        [SerializeField] private float transitionDelay = 1f;
        
        [Tooltip("终点特效")]
        [SerializeField] private ParticleSystem exitParticles;

        private bool _isTriggered;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player") || _isTriggered) return;

            _isTriggered = true;

            // 播放终点特效
            if (exitParticles != null)
            {
                exitParticles.Play();
            }

            // 延迟加载下一关
            Invoke(nameof(CompleteLevel), transitionDelay);
        }

        private void CompleteLevel()
        {
            GameManager gm = GameManager.Instance;
            if (gm != null)
            {
                gm.LoadNextLevel();
            }
        }

        /// <summary>
        /// 重置终点状态
        /// </summary>
        public void ResetExit()
        {
            _isTriggered = false;
        }
    }
}
