/// <summary>
/// 敌人基类控制器
/// 提供基础敌人行为：巡逻、追踪、攻击
/// </summary>

using UnityEngine;

namespace PixelAdventure.Game
{
    public enum EnemyState
    {
        Idle,
        Patrol,
        Chase,
        Attack,
        Stunned,
        Dead
    }

    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class EnemyController : MonoBehaviour
    {
        [Header("=== 基础设置 ===")]
        [Tooltip("最大生命值")]
        [SerializeField] protected int maxHealth = 2;
        
        [Tooltip("移动速度")]
        [SerializeField] protected float moveSpeed = 48f;
        
        [Tooltip("检测玩家的范围")]
        [SerializeField] protected float detectionRange = 5f;
        
        [Tooltip("攻击范围")]
        [SerializeField] protected float attackRange = 1.5f;
        
        [Tooltip("攻击冷却时间")]
        [SerializeField] protected float attackCooldown = 1f;
        
        [Tooltip("被击败后给予的分数")]
        [SerializeField] protected int defeatScore = 200;

        [Header("=== 巡逻设置 ===")]
        [Tooltip("巡逻路径点A")]
        [SerializeField] protected Transform patrolPointA;
        
        [Tooltip("巡逻路径点B")]
        [SerializeField] protected Transform patrolPointB;
        
        [Tooltip("到达路径点后等待时间")]
        [SerializeField] protected float patrolWaitTime = 2f;

        [Header("=== 视觉效果 ===")]
        [Tooltip("受伤闪烁次数")]
        [SerializeField] protected int hurtFlashCount = 3;
        
        [Tooltip("受伤闪烁间隔")]
        [SerializeField] protected float hurtFlashInterval = 0.1f;

        protected Rigidbody2D _rb;
        protected SpriteRenderer _spriteRenderer;
        protected EnemyState _currentState;
        protected int _currentHealth;
        protected float _attackCooldownTimer;
        protected float _patrolWaitTimer;
        protected bool _isMovingToA = true;
        protected Transform _playerTransform;
        protected bool _isDead;

        protected virtual void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _currentHealth = maxHealth;
            _currentState = EnemyState.Patrol;
        }

        protected virtual void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                _playerTransform = player.transform;
            }
        }

        protected virtual void Update()
        {
            if (_isDead) return;

            UpdateTimers();
            UpdateState();
        }

        protected virtual void FixedUpdate()
        {
            if (_isDead) return;

            switch (_currentState)
            {
                case EnemyState.Patrol:
                    HandlePatrol();
                    break;
                case EnemyState.Chase:
                    HandleChase();
                    break;
                case EnemyState.Attack:
                    HandleAttack();
                    break;
            }
        }

        #region 状态更新

        protected virtual void UpdateTimers()
        {
            _attackCooldownTimer -= Time.deltaTime;
            _patrolWaitTimer -= Time.deltaTime;
        }

        protected virtual void UpdateState()
        {
            if (_playerTransform == null) return;

            float distToPlayer = Vector2.Distance(transform.position, _playerTransform.position);

            switch (_currentState)
            {
                case EnemyState.Patrol:
                    if (distToPlayer <= detectionRange)
                    {
                        _currentState = EnemyState.Chase;
                    }
                    break;

                case EnemyState.Chase:
                    if (distToPlayer > detectionRange * 1.5f)
                    {
                        _currentState = EnemyState.Patrol;
                    }
                    else if (distToPlayer <= attackRange && _attackCooldownTimer <= 0f)
                    {
                        _currentState = EnemyState.Attack;
                    }
                    break;

                case EnemyState.Attack:
                    if (_attackCooldownTimer > 0f)
                    {
                        _currentState = EnemyState.Chase;
                    }
                    break;
            }
        }

        #endregion

        #region 行为实现

        protected virtual void HandlePatrol()
        {
            if (patrolPointA == null || patrolPointB == null) return;

            if (_patrolWaitTimer > 0f) return;

            Transform target = _isMovingToA ? patrolPointA : patrolPointB;
            Vector2 direction = (target.position - transform.position).normalized;

            _rb.velocity = new Vector2(direction.x * moveSpeed / 16f, _rb.velocity.y);

            // 到达路径点
            if (Vector2.Distance(transform.position, target.position) < 0.2f)
            {
                _isMovingToA = !_isMovingToA;
                _patrolWaitTimer = patrolWaitTime;
            }

            // 更新朝向
            if (_spriteRenderer != null)
            {
                _spriteRenderer.flipX = direction.x < 0;
            }
        }

        protected virtual void HandleChase()
        {
            if (_playerTransform == null) return;

            Vector2 direction = (_playerTransform.position - transform.position).normalized;
            _rb.velocity = new Vector2(direction.x * moveSpeed * 1.5f / 16f, _rb.velocity.y);

            if (_spriteRenderer != null)
            {
                _spriteRenderer.flipX = direction.x < 0;
            }
        }

        protected virtual void HandleAttack()
        {
            // 基类中简单实现，子类可重写
            _attackCooldownTimer = attackCooldown;
        }

        #endregion

        #region 受伤和死亡

        public virtual void TakeDamage(int damage)
        {
            _currentHealth -= damage;

            if (_currentHealth <= 0)
            {
                Die();
            }
            else
            {
                // 受伤闪烁效果
                StartCoroutine(HurtFlash());
            }
        }

        protected virtual void Die()
        {
            _isDead = true;
            _currentState = EnemyState.Dead;

            // 给予分数
            GameManager gm = GameManager.Instance;
            if (gm != null)
            {
                gm.AddScore(defeatScore);
            }

            // 简单的死亡效果
            if (_spriteRenderer != null)
            {
                _spriteRenderer.enabled = false;
            }

            Destroy(gameObject, 0.5f);
        }

        protected System.Collections.IEnumerator HurtFlash()
        {
            for (int i = 0; i < hurtFlashCount; i++)
            {
                if (_spriteRenderer != null) _spriteRenderer.enabled = false;
                yield return new WaitForSeconds(hurtFlashInterval);
                if (_spriteRenderer != null) _spriteRenderer.enabled = true;
                yield return new WaitForSeconds(hurtFlashInterval);
            }
        }

        #endregion

        #region 碰撞检测

        protected virtual void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                // 检测玩家是否从上方踩踏
                foreach (ContactPoint2D contact in collision.contacts)
                {
                    if (contact.normal.y < -0.5f)
                    {
                        // 玩家踩踏 - 对敌人造成伤害
                        TakeDamage(1);

                        // 给玩家一个弹跳力
                        PlayerController pc = collision.gameObject.GetComponent<PlayerController>();
                        if (pc != null)
                        {
                            pc.ApplyExternalForce(Vector2.up * 200f);
                        }
                        return;
                    }
                }

                // 玩家侧面碰撞 - 对玩家造成伤害
                GameManager gm = GameManager.Instance;
                if (gm != null)
                {
                    gm.PlayerTakeDamage(1);
                }
            }
        }

        #endregion
    }
}
