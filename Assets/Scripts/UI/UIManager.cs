/// <summary>
/// UI管理器
/// 处理HUD、暂停菜单、游戏结束界面等
/// </summary>

using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace PixelAdventure.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("=== HUD 元素 ===")]
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private TextMeshProUGUI healthText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI coinsText;
        [SerializeField] private Image[] healthHearts;

        [Header("=== 暂停菜单 ===")]
        [SerializeField] private GameObject pauseMenuPanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;

        [Header("=== 游戏结束界面 ===")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private TextMeshProUGUI gameOverText;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button gameOverMainMenuButton;

        [Header("=== 过渡效果 ===")]
        [SerializeField] private Animator transitionAnimator;
        [SerializeField] private float transitionTime = 1f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            // 绑定按钮事件
            if (resumeButton != null) resumeButton.onClick.AddListener(OnResumeClicked);
            if (restartButton != null) restartButton.onClick.AddListener(OnRestartClicked);
            if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenuClicked);
            if (retryButton != null) retryButton.onClick.AddListener(OnRestartClicked);
            if (gameOverMainMenuButton != null) gameOverMainMenuButton.onClick.AddListener(OnMainMenuClicked);

            // 订阅游戏事件
            GameManager gm = GameManager.Instance;
            if (gm != null)
            {
                gm.OnHealthChanged += UpdateHealthDisplay;
                gm.OnScoreChanged += UpdateScoreDisplay;
                gm.OnCoinsChanged += UpdateCoinsDisplay;
                gm.OnStateChanged += HandleStateChanged;
            }

            // 初始状态
            HideAllPanels();
            if (hudPanel != null) hudPanel.SetActive(true);
        }

        private void Update()
        {
            // ESC键暂停
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                GameManager gm = GameManager.Instance;
                if (gm != null)
                {
                    gm.TogglePause();
                }
            }
        }

        /// <summary>
        /// 更新生命值显示
        /// </summary>
        private void UpdateHealthDisplay(int health)
        {
            if (healthText != null)
            {
                healthText.text = health.ToString();
            }

            // 更新心形图标
            if (healthHearts != null)
            {
                for (int i = 0; i < healthHearts.Length; i++)
                {
                    if (healthHearts[i] != null)
                    {
                        healthHearts[i].enabled = i < health;
                    }
                }
            }
        }

        /// <summary>
        /// 更新分数显示
        /// </summary>
        private void UpdateScoreDisplay(int score)
        {
            if (scoreText != null)
            {
                scoreText.text = score.ToString("D6");
            }
        }

        /// <summary>
        /// 更新金币显示
        /// </summary>
        private void UpdateCoinsDisplay(int coins)
        {
            if (coinsText != null)
            {
                coinsText.text = $"x{coins}";
            }
        }

        /// <summary>
        /// 处理游戏状态变化
        /// </summary>
        private void HandleStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Playing:
                    HideAllPanels();
                    if (hudPanel != null) hudPanel.SetActive(true);
                    break;
                case GameState.Paused:
                    if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
                    break;
                case GameState.GameOver:
                    HideAllPanels();
                    if (gameOverPanel != null) gameOverPanel.SetActive(true);
                    break;
                case GameState.Victory:
                    HideAllPanels();
                    if (gameOverPanel != null)
                    {
                        gameOverPanel.SetActive(true);
                        if (gameOverText != null) gameOverText.text = "Victory!";
                    }
                    break;
            }
        }

        /// <summary>
        /// 隐藏所有面板
        /// </summary>
        private void HideAllPanels()
        {
            if (hudPanel != null) hudPanel.SetActive(false);
            if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
        }

        // 按钮回调
        private void OnResumeClicked()
        {
            GameManager gm = GameManager.Instance;
            if (gm != null) gm.TogglePause();
        }

        private void OnRestartClicked()
        {
            GameManager gm = GameManager.Instance;
            if (gm != null) gm.RestartLevel();
        }

        private void OnMainMenuClicked()
        {
            GameManager gm = GameManager.Instance;
            if (gm != null) gm.ReturnToMainMenu();
        }

        private void OnDestroy()
        {
            GameManager gm = GameManager.Instance;
            if (gm != null)
            {
                gm.OnHealthChanged -= UpdateHealthDisplay;
                gm.OnScoreChanged -= UpdateScoreDisplay;
                gm.OnCoinsChanged -= UpdateCoinsDisplay;
                gm.OnStateChanged -= HandleStateChanged;
            }
        }
    }
}
