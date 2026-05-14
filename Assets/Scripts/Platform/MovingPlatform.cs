/// <summary>
/// 移动平台控制器
/// 支持平台在路径点之间循环移动
/// 玩家站在移动平台上会随平台一起移动
/// </summary>

using UnityEngine;
using System.Collections.Generic;

namespace PixelAdventure.Platform
{
    public class MovingPlatform : MonoBehaviour
    {
        [Header("=== 移动平台设置 ===")]
        [Tooltip("路径点列表")]
        [SerializeField] private List<Vector2> waypoints = new List<Vector2>();
        
        [Tooltip("移动速度 (像素/秒)")]
        [SerializeField] private float moveSpeed = 32f;
        
        [Tooltip("到达路径点后的等待时间 (秒)")]
        [SerializeField] private float waitTimeAtWaypoint = 1f;
        
        [Tooltip("是否循环移动")]
        [SerializeField] private bool loop = true;
        
        [Tooltip("是否往返移动")]
        [SerializeField] private bool pingPong = false;

        [Header("=== 缓动设置 ===")]
        [Tooltip("是否使用缓动")]
        [SerializeField] private bool useEasing = true;
        
        [Tooltip("缓动曲线")]
        [SerializeField] private AnimationCurve easingCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private int _currentWaypointIndex;
        private int _direction = 1;
        private float _waitTimer;
        private bool _isWaiting;
        private Vector2 _previousPosition;
        private Rigidbody2D _rb;
        private HashSet<Transform> _passengers;

        public Vector2 PlatformVelocity { get; private set; }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _passengers = new HashSet<Transform>();

            if (_rb == null)
            {
                _rb = gameObject.AddComponent<Rigidbody2D>();
            }
            _rb.bodyType = RigidbodyType2D.Kinematic;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            if (waypoints.Count == 0)
            {
                waypoints.Add(transform.position);
                waypoints.Add(transform.position + Vector2.right * 64f / 16f);
            }
        }

        private void Start()
        {
            _previousPosition = _rb.position;
        }

        private void FixedUpdate()
        {
            if (waypoints.Count < 2) return;

            if (_isWaiting)
            {
                _waitTimer -= Time.fixedDeltaTime;
                if (_waitTimer <= 0f)
                {
                    _isWaiting = false;
                }
                PlatformVelocity = Vector2.zero;
                MovePassengers(Vector2.zero);
                return;
            }

            Vector2 targetPosition = waypoints[_currentWaypointIndex];
            float distance = Vector2.Distance(_rb.position, targetPosition);

            if (distance < 0.01f)
            {
                _rb.position = targetPosition;
                AdvanceWaypoint();
            }
            else
            {
                float step = moveSpeed * Time.fixedDeltaTime / 16f; // 转换像素/秒为Unity单位/秒

                if (useEasing)
                {
                    // 计算当前段的总距离和进度
                    float totalSegmentDistance = Vector2.Distance(
                        waypoints[_currentWaypointIndex],
                        waypoints[(_currentWaypointIndex - _direction + waypoints.Count) % waypoints.Count]
                    );
                    float progress = 1f - (distance / totalSegmentDistance);
                    float easedProgress = easingCurve.Evaluate(progress);
                    step *= easedProgress;
                }

                Vector2 newPosition = Vector2.MoveTowards(_rb.position, targetPosition, step);
                PlatformVelocity = (newPosition - _rb.position) / Time.fixedDeltaTime;
                
                _rb.MovePosition(newPosition);
                MovePassengers(PlatformVelocity * Time.fixedDeltaTime);
            }

            _previousPosition = _rb.position;
        }

        private void AdvanceWaypoint()
        {
            _isWaiting = true;
            _waitTimer = waitTimeAtWaypoint;

            if (pingPong)
            {
                if (_currentWaypointIndex >= waypoints.Count - 1)
                    _direction = -1;
                else if (_currentWaypointIndex <= 0)
                    _direction = 1;
                
                _currentWaypointIndex += _direction;
            }
            else if (loop)
            {
                _currentWaypointIndex = (_currentWaypointIndex + 1) % waypoints.Count;
            }
            else
            {
                _currentWaypointIndex++;
                if (_currentWaypointIndex >= waypoints.Count)
                    _currentWaypointIndex = 0;
            }
        }

        /// <summary>
        /// 移动所有站在平台上的玩家/NPC
        /// </summary>
        private void MovePassengers(Vector2 delta)
        {
            foreach (Transform passenger in _passengers)
            {
                if (passenger != null)
                {
                    passenger.position += (Vector3)delta;
                }
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            // 检测是否从上方落下
            if (collision.gameObject.CompareTag("Player"))
            {
                foreach (ContactPoint2D contact in collision.contacts)
                {
                    if (contact.normal.y < -0.5f) // 玩家在平台上方
                    {
                        _passengers.Add(collision.transform);
                        break;
                    }
                }
            }
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                _passengers.Remove(collision.transform);
            }
        }

        /// <summary>
        /// 在编辑器中绘制路径点连线
        /// </summary>
        private void OnDrawGizmos()
        {
            if (waypoints == null || waypoints.Count < 2) return;

            Gizmos.color = Color.green;
            for (int i = 0; i < waypoints.Count; i++)
            {
                Gizmos.DrawWireSphere(waypoints[i], 0.2f);
                if (i < waypoints.Count - 1)
                {
                    Gizmos.DrawLine(waypoints[i], waypoints[i + 1]);
                }
                else if (loop)
                {
                    Gizmos.DrawLine(waypoints[i], waypoints[0]);
                }
            }
        }
    }
}
