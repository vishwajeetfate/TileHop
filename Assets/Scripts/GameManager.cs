using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    // ====== CONSTANTS ======
    private const string KEY_HIGHSCORE = "HighScore";
    private const string KEY_DIAMONDS = "Diamonds";
    private const float PLAYERPREFS_SAVE_INTERVAL = 30f;

    // ====== UI PANELS ======
    [Header("UI Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject gamePanel;
    [SerializeField] private GameObject gameOverPanel;

    private UIPanelFader mainMenuFader;
    private UIPanelFader gamePanelFader;
    private UIPanelFader gameOverFader;

    [Header("Main Menu UI")]
    [SerializeField] private TMP_Text totalDiamondText;
    [SerializeField] private TMP_Text highScoreTextMenu;

    [Header("Game UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text runDiamondText;

    [Header("Game Over UI")]
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text finalHighScoreText;
    [SerializeField] private TMP_Text finalTotalDiamondText;

    [Header("Gameplay References")]
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject ball;
    [SerializeField] private Block blockPrefab;
    [SerializeField] private GameObject shadowPrefab;
    [SerializeField] private Vector3 startPos;
    [SerializeField] private Vector3 offset;

    [SerializeField] private CameraFollow cameraFollow;

    [Header("Combo UI")]
    [SerializeField] private ComboText comboTextEffect;
    [SerializeField, Range(0.1f, 2f)] private float comboThreshold = 1f;

    // ====== GAME STATE ======
    private int score;
    private int combo;
    private int runDiamonds;
    private int totalDiamonds;
    private int highScore;
    private bool musicStarted;
    private bool isGameRunning;
    private bool isCombo;

    private Coroutine blockSpawnCoroutine;
    private Player playerComp;
    private Ball ballComp;

    // Shadow pooling
    private Queue<GameObject> shadowPool = new Queue<GameObject>();
    [SerializeField] private int shadowPoolInitial = 10;

    private float prefsSaveTimer;
    
    // Score animation (NO DOTWEEN)
    private bool isScoreAnimating = false;
    private float scoreAnimTimer = 0f;
    private Vector3 scoreBaseScale;
    private const float SCORE_ANIM_DURATION = 0.2f;
    private const float SCORE_PUNCH_SCALE = 0.3f;

    public static GameManager instance;

    public delegate void SetComboAnimation(bool isCombo);
    public event SetComboAnimation updateComboAnimation;

    public bool IsCombo
    {
        get => isCombo;
        set
        {
            if (isCombo == value) return;
            isCombo = value;
            updateComboAnimation?.Invoke(isCombo);
        }
    }

    public int CurrentCombo => combo;

    public enum GameState { MainMenu, InGame, GameOver }
    public GameState CurrentState { get; private set; } = GameState.MainMenu;

    public bool CanSpawnBlocks => isGameRunning && gamePanel != null && gamePanel.activeSelf;

    // ====== UNITY EVENTS ======
    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);

        if (player != null) playerComp = player.GetComponent<Player>();
        if (ball != null) ballComp = ball.GetComponent<Ball>();

        for (int i = 0; i < shadowPoolInitial; i++)
        {
            var s = Instantiate(shadowPrefab, transform);
            s.SetActive(false);
            shadowPool.Enqueue(s);
        }
    }

    private void Start()
    {
        // PERFORMANCE: Set target frame rate
        Application.targetFrameRate = 60;
        
        SetupFaders();
        LoadPlayerData();
        ShowMainMenu();

        IsCombo = false;
        isGameRunning = false;
        blockSpawnCoroutine = null;
        prefsSaveTimer = 0f;
        
        if (scoreText != null)
            scoreBaseScale = scoreText.transform.localScale;
    }

    private void OnDestroy()
    {
        if (blockSpawnCoroutine != null) StopCoroutine(blockSpawnCoroutine);
    }

    // ====== INITIAL SETUP ======
    private void SetupFaders()
    {
        mainMenuFader = GetOrAddFader(mainMenuPanel);
        gamePanelFader = GetOrAddFader(gamePanel);
        gameOverFader = GetOrAddFader(gameOverPanel);
    }

    private UIPanelFader GetOrAddFader(GameObject panel)
    {
        if (panel == null) return null;
        var fader = panel.GetComponent<UIPanelFader>();
        return fader != null ? fader : panel.AddComponent<UIPanelFader>();
    }

    // ====== PLAYER DATA ======
    private void LoadPlayerData()
    {
        highScore = PlayerPrefs.GetInt(KEY_HIGHSCORE, 0);
        totalDiamonds = PlayerPrefs.GetInt(KEY_DIAMONDS, 0);

        if (totalDiamondText != null) totalDiamondText.SetText("{0}", totalDiamonds);
        if (highScoreTextMenu != null) highScoreTextMenu.SetText("BEST : {0}", highScore);
    }

    private void SavePlayerData()
    {
        PlayerPrefs.SetInt(KEY_HIGHSCORE, highScore);
        PlayerPrefs.SetInt(KEY_DIAMONDS, totalDiamonds);
        PlayerPrefs.Save();
    }

    // ====== PANEL CONTROL ======
    private void ShowMainMenu()
    {
        CurrentState = GameState.MainMenu;

        mainMenuFader?.Show();
        gamePanelFader?.Hide(0f);
        gameOverFader?.Hide(0f);

        musicStarted = false;
    }

    public void ShowGamePanel()
    {
        CurrentState = GameState.InGame;

        mainMenuFader?.Hide();
        gamePanelFader?.Show();
        gameOverFader?.Hide();

        if (player != null) player.SetActive(true);
        if (ball != null) ball.SetActive(true);

        isGameRunning = true;

        if (blockSpawnCoroutine != null) StopCoroutine(blockSpawnCoroutine);
        blockSpawnCoroutine = StartCoroutine(SpawnBlocksWhileActive());
    }

    private void ShowGameOverPanel()
    {
        CurrentState = GameState.GameOver;
        isGameRunning = false;

        if (blockSpawnCoroutine != null)
        {
            StopCoroutine(blockSpawnCoroutine);
            blockSpawnCoroutine = null;
        }

        mainMenuFader?.Hide();
        gamePanelFader?.Hide();
        gameOverFader?.Show();

        DeactivateGameplayObjects();
        
        if (BlockManager.instance != null)
            BlockManager.instance.RecycleAllBlocks();
    }

    private void DeactivateGameplayObjects()
    {
        if (player != null) player.SetActive(false);
        if (ball != null) ball.SetActive(false);
    }

    // ====== GAME FLOW ======
    public void GameStart()
    {
        ShowGamePanel();
        SpawnInitialBlocks(5);

        playerComp?.StartGame();
        if (player != null) player.GetComponent<Player>().hasGameStarted = true;
        if (ball != null) ball.GetComponent<Ball>().hasGameStarted = true;

        if (!musicStarted && MusicManager.instance != null)
        {
            MusicManager.instance.StartMusic();
            musicStarted = true;
        }

        prefsSaveTimer = 0f;
    }

    // ====== SCORING & COMBOS ======
    public void UpdateScore(GameObject currentBlock)
    {
        if (player == null) return;

        Vector3 playerPos = player.transform.position;
        Vector3 blockPos = currentBlock.transform.position;

        if (Mathf.Abs(playerPos.x - blockPos.x) < comboThreshold)
        {
            combo++;
            IsCombo = true;
        }
        else
        {
            combo = 1;
            IsCombo = false;
        }

        if (shadowPrefab != null)
        {
            SpawnShadow(currentBlock.transform.position + shadowPrefab.transform.position);
        }

        score += combo;

        if (scoreText != null)
        {
            scoreText.SetText("{0}", score);
            
            // MANUAL PUNCH SCALE (NO DOTWEEN)
            isScoreAnimating = true;
            scoreAnimTimer = 0f;
        }

        comboTextEffect?.ShowCombo(combo);
    }

    // ====== DIAMOND MANAGEMENT ======
    public void UpdateDiamond()
    {
        runDiamonds++;
        totalDiamonds++;

        if (runDiamondText != null) runDiamondText.SetText("{0}", runDiamonds);
        if (totalDiamondText != null) totalDiamondText.SetText("{0}", totalDiamonds);
    }

    // ====== GAME OVER ======
    public void GameOver()
    {
        SoundManager.instance?.PlayGameOverSound();

        if (cameraFollow != null) cameraFollow.canFollow = false;

        if (score > highScore)
        {
            highScore = score;
        }

        SavePlayerData();

        StartCoroutine(GameOverCinematic());
    }

    private IEnumerator GameOverCinematic()
    {
        Time.timeScale = 0.2f;
        yield return new WaitForSecondsRealtime(0.3f);
        Time.timeScale = 1f;

        ShowGameOverPanel();

        // MANUAL SCORE COUNT UP (NO DOTWEEN)
        StartCoroutine(AnimateScoreCountUp());

        finalHighScoreText.SetText("BEST : {0}", highScore);
        finalTotalDiamondText.SetText("{0}", totalDiamonds);

        MusicManager.instance?.StopMusic();
    }
    
    private IEnumerator AnimateScoreCountUp()
    {
        int displayScore = 0;
        float duration = 1f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            displayScore = Mathf.RoundToInt(Mathf.Lerp(0, score, elapsed / duration));
            finalScoreText.SetText("SCORE : {0}", displayScore);
            yield return null;
        }
        
        finalScoreText.SetText("SCORE : {0}", score);
    }

    // ====== RESTART / QUIT ======
    public void GameRestart()
    {
        SoundManager.instance?.PlayButtonClickSound();

        if (blockSpawnCoroutine != null)
            StopCoroutine(blockSpawnCoroutine);

        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    public void GameQuit()
    {
        SoundManager.instance?.PlayButtonClickSound();

    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
    }

    // ====== BLOCK SPAWN LOOP ======
    private IEnumerator SpawnBlocksWhileActive()
    {
        var wait = new WaitForSeconds(1f);

        while (isGameRunning)
        {
            SpawnBlock();
            yield return wait;
        }
    }

    public void SpawnBlock()
    {
        if (!CanSpawnBlocks) return;
        if (BlockPool.instance == null) return;

        startPos += offset;
        float xPos = Random.Range(-8f, 8f);
        Vector3 spawnPos = startPos + new Vector3(xPos, 0, 0);

        Block block = BlockPool.instance.GetBlock(spawnPos);
        if (block == null) return;

        // SIMPLIFIED: No movement properties needed
        block.cachedPos = spawnPos;
    }

    private void SpawnInitialBlocks(int count)
    {
        for (int i = 0; i < count; i++)
            SpawnBlock();
    }

    // ====== SIMPLE SHADOW POOL ======
    private GameObject SpawnShadow(Vector3 pos)
    {
        GameObject s = shadowPool.Count > 0 ? shadowPool.Dequeue() : Instantiate(shadowPrefab, transform);
        s.transform.position = pos;
        s.SetActive(true);

        StartCoroutine(RecycleShadowAfter(s, 3f));
        return s;
    }

    private IEnumerator RecycleShadowAfter(GameObject obj, float t)
    {
        yield return new WaitForSeconds(t);
        obj.SetActive(false);
        shadowPool.Enqueue(obj);
    }

    // ====== UNITY UPDATE ======
    private void Update()
    {
        if (isGameRunning)
        {
            // Periodic saves
            prefsSaveTimer += Time.deltaTime;
            if (prefsSaveTimer >= PLAYERPREFS_SAVE_INTERVAL)
            {
                prefsSaveTimer = 0f;
                PlayerPrefs.SetInt(KEY_DIAMONDS, totalDiamonds);
                PlayerPrefs.Save();
            }
        }
        
        // MANUAL SCORE PUNCH ANIMATION (NO DOTWEEN)
        if (isScoreAnimating && scoreText != null)
        {
            scoreAnimTimer += Time.deltaTime;
            
            if (scoreAnimTimer >= SCORE_ANIM_DURATION)
            {
                scoreText.transform.localScale = scoreBaseScale;
                isScoreAnimating = false;
            }
            else
            {
                float progress = scoreAnimTimer / SCORE_ANIM_DURATION;
                float punchAmount = Mathf.Sin(progress * Mathf.PI) * SCORE_PUNCH_SCALE;
                scoreText.transform.localScale = scoreBaseScale * (1f + punchAmount);
            }
        }
    }
}