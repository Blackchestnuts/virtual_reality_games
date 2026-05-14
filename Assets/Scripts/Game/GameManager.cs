/// <summary>
/// 游戏管理器
/// 负责游戏全局状态管理、关卡加载、玩家重生等
/// </summary>

using UnityEngine;
using UnityEngine.SceneManagement;

namespace PixelAdventure.Game
{
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver,
        Victory
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("=== 游戏设置 ===")]
        [Tooltip("玩家预制体")]
        [SerializeField] private GameObject playerPrefab;
        
        [Tooltip("玩家初始生成点")]
        [SerializeField] private Transform spawnPoint;
        
        [Tooltip("重生延迟时间 (秒)")]
        [SerializeField] private float respawnDelay = 1.5f;
        
        [Tooltip("最大生命值")]
        [SerializeField] private int maxHealth = 3;

        [Header("=== 关卡设置 ===")]
        [Tooltip("当前关卡索引")]
        [SerializeField] private int currentLevelIndex = 0;
        
        [Tooltip("关卡名称列表")]
        [SerializeField] private string[] levelNames = { "Level_01", "Level_02", "Level_03" };

        // 游戏状态
        private GameState _currentState;
        private int _currentHealth;
        private int _score;
        private int _coins;
        private GameObject _playerInstance;
        private Vector3 _lastCheckpoint;

        // 事件
        public event System.Action<GameState> OnStateChanged;
        public event System.Action<int> OnHealthChanged;
        public event System.Action<int> OnScoreChanged;
        public event System.Action<int> OnCoinsChanged;

        // 属性
        public GameState CurrentState => _currentState;
        public int CurrentHealth => _currentHealth;
        public int Score => _score;
        public int Coins => _coins;

        private void Awake()
        {
            // 单例模式
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            _currentHealth = maxHealth;
            _currentState = GameState.Playing;
            
            if (spawnPoint != null)
            {
                _lastCheckpoint = spawnPoint.position;
            }
            
            SpawnPlayer();
        }

        /// <summary>
        /// 生成玩家
        /// </summary>
        private void SpawnPlayer()
        {
            if (playerPrefab == null)
            {
                // 尝试查找现有玩家
                _playerInstance = GameObject.FindGameObjectWithTag("Player");
                if (_playerInstance == null)
                {
                    Debug.LogWarning("GameManager: 未找到玩家预制体或现有玩家对象");
                }
                return;
            }

            Vector3 spawnPos = _lastCheckpoint != Vector3.zero ? _lastCheckpoint : transform.position;
            _playerInstance = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
        }

        /// <summary>
        /// 切换游戏状态
        /// </summary>
        public void SetState(GameState newState)
        {
            if (_currentState == newState) return;

            GameState oldState = _currentState;
            _currentState = newState;

            switch (newState)
            {
                case GameState.Playing:
                    Time.timeScale = 1f;
                    break;
                case GameState.Paused:
                    Time.timeScale = 0f;
                    break;
                case GameState.GameOver:
                    Time.timeScale = 0f;
                    break;
                case GameState.Victory:
                    Time.timeScale = 0.5f;
                    break;
            }

            OnStateChanged?.Invoke(newState);
        }

        /// <summary>
        /// 玩家受伤
        /// </summary>
        public void PlayerTakeDamage(int damage = 1)
        {
            _currentHealth -= damage;
            OnHealthChanged?.Invoke(_currentHealth);

            if (_currentHealth <= 0)
            {
                PlayerDeath();
            }
            else
            {
                // 受伤无敌帧等
                Player.PlayerController pc = FindFirstObjectByType<Player.PlayerController>();
                if (pc != null)
                {
                    // 可以添加击退效果
                    pc.ApplyExternalForce(Vector2.up * 100f);
                }
            }
        }

        /// <summary>
        /// 玩家死亡
        /// </summary>
        private void PlayerDeath()
        {
            SetState(GameState.GameOver);
            Invoke(nameof(RespawnPlayer), respawnDelay);
        }

        /// <summary>
        /// 重生玩家
        /// </summary>
        private void RespawnPlayer()
        {
            _currentHealth = maxHealth;
            OnHealthChanged?.(_currentHealth);

            if (_playerInstance != null)
            {
                Player.PlayerController pc = _playerInstance.GetComponent<Player.PlayerController>();
                if (pc != null)
                {
                    pc.TeleportTo(_lastCheckpoint);
                    pc.ResetState();
                }
            }

            SetState(GameState.Playing);
        }

        /// <summary>
        /// 设置检查点
        /// </summary>
        public void SetCheckpoint(Vector3 position)
        {
            _lastCheckpoint = position;
        }

        /// <summary>
        /// 增加分数
        /// </summary>
        public void AddScore(int amount)
        {
            _score += amount;
            OnScoreChanged?.Invoke(_score);
        }

        /// <summary>
        /// 增加金币
        /// </summary>
        public void AddCoin()
        {
            _coins++;
            OnCoinsChanged?.Invoke(_coins);
        }

        /// <summary>
        /// 恢复生命值
        /// </summary>
        public void Heal(int amount)
        {
            _currentHealth = Mathf.Min(_currentHealth + amount, maxHealth);
            OnHealthChanged?.Invoke(_currentHealth);
        }

        /// <summary>
        /// 加载下一关
        /// </summary>
        public void LoadNextLevel()
        {
            currentLevelIndex++;
            if (currentLevelIndex < levelNames.Length)
            {
                SceneManager.LoadScene(levelNames[currentLevelIndex]);
            }
            else
            {
                SetState(GameState.Victory);
            }
        }

        /// <summary>
        /// 重新开始当前关卡
        /// </summary>
        public void RestartLevel()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            _currentHealth = maxHealth;
            _score = 0;
            _coins = 0;
            SetState(GameState.Playing);
        }

        /// <summary>
        /// 返回主菜单
        /// </summary>
        public void ReturnToMainMenu()
        {
            SceneManager.LoadScene("MainMenu");
            SetState(GameState.MainMenu);
        }

        /// <summary>
        /// 暂停/继续游戏
        /// </summary>
        public void TogglePause()
        {
            if (_currentState == GameState.Playing)
                SetState(GameState.Paused);
            else if (_currentState == GameState.Paused)
                SetState(GameState.Playing);
        }
    }
}
