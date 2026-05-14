/// <summary>
/// 危险区域控制器
/// 处理尖刺、深渊等危险区域
/// </summary>

using UnityEngine;

namespace PixelAdventure.Game
{
    public enum HazardType
    {
        InstantDeath,
        Damage,
        SlowZone,
        KnockbackZone
    }

    public class Hazard : MonoBehaviour
    {
        [Header("=== 危险区域设置 ===")]
        [Tooltip("危险类型")]
        [SerializeField] private HazardType hazardType = HazardType.InstantDeath;
        
        [Tooltip("伤害值 (仅Damage类型)")]
        [SerializeField] private int damageAmount = 1;
        
        [Tooltip("减速比例 (仅SlowZone类型, 0-1)")]
        [SerializeField] [Range(0.1f, 1f)] private float slowMultiplier = 0.5f;
        
        [Tooltip("击退力度 (仅KnockbackZone类型)")]
        [SerializeField] private float knockbackForce = 200f;
        
        [Tooltip("击退方向")]
        [SerializeField] private Vector2 knockbackDirection = Vector2.up;

        [Header("=== 视觉效果 ===")]
        [Tooltip("是否使用触发器")]
        [SerializeField] private bool useTrigger = true;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!useTrigger) return;
            if (!other.CompareTag("Player")) return;

            ApplyHazard(other.gameObject);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (useTrigger) return;
            if (!collision.gameObject.CompareTag("Player")) return;

            ApplyHazard(collision.gameObject);
        }

        /// <summary>
        /// 应用危险效果
        /// </summary>
        private void ApplyHazard(GameObject player)
        {
            Player.PlayerController pc = player.GetComponent<Player.PlayerController>();
            GameManager gm = GameManager.Instance;

            switch (hazardType)
            {
                case HazardType.InstantDeath:
                    if (gm != null) gm.PlayerTakeDamage(int.MaxValue);
                    break;

                case HazardType.Damage:
                    if (gm != null) gm.PlayerTakeDamage(damageAmount);
                    break;

                case HazardType.SlowZone:
                    // 减速效果可以通过修改PlayerController参数实现
                    // 这里简单实现
                    break;

                case HazardType.KnockbackZone:
                    if (pc != null)
                    {
                        Vector2 force = knockbackDirection.normalized * knockbackForce;
                        pc.ApplyExternalForce(force);
                    }
                    break;
            }
        }
    }
}
