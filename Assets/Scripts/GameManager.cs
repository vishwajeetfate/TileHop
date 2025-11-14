using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;

/// <summary>
/// Central game controller managing UI flow, scoring, combos, and transitions.
/// Includes DOTween animations, smooth UI fades, combo effects, and persistent data.
/// </summary>
public class GameManager : MonoBehaviour
{
    // ====== CONSTANTS ======
    private const string KEY_HIGHSCORE = "HighScore";
    private const string KEY_DIAMONDS = "Diamonds";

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
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private GameObject shadowPrefab;
    [SerializeField] private Vector3 startPos;
    [SerializeField] private Vector3 offset;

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

    public static GameManager instance;

    public delegate void SetComboAnimation(bool isCombo);
    public event SetComboAnimation updateComboAnimation;

    public bool IsCombo
    {
        get => isCombo;
        set
        {
            isCombo = value;
            updateComboAnimation?.Invoke(isCombo);
        }
    }

    public int CurrentCombo => combo;

    public enum GameState { MainMenu, InGame, GameOver }
    public GameState CurrentState { get; private set; } = GameState.MainMenu;

    // ====== BACKWARDS-COMPATIBILITY FOR MUSIC MANAGER ======
    /// <summary>
    /// Used by MusicManager to check if blocks can currently be spawned.
    /// </summary>
    public bool CanSpawnBlocks => isGameRunning && gamePanel != null && gamePanel.activeSelf;

    // ====== UNITY EVENTS ======
    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        SetupFaders();
        LoadPlayerData();
        ShowMainMenu();
        IsCombo = false;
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
        var fader = panel.GetComponent<UIPanelFader>();
        return fader != null ? fader : panel.AddComponent<UIPanelFader>();
    }

    // ====== PLAYER DATA ======
    private void LoadPlayerData()
    {
        highScore = PlayerPrefs.GetInt(KEY_HIGHSCORE, 0);
        totalDiamonds = PlayerPrefs.GetInt(KEY_DIAMONDS, 0);

        totalDiamondText.text = totalDiamonds.ToString();
        highScoreTextMenu.text = $"BEST : {highScore}";
    }

    // ====== PANEL CONTROL ======
    private void ShowMainMenu()
    {
        CurrentState = GameState.MainMenu;

        mainMenuFader.Show();
        gamePanelFader.Hide(0f);
        gameOverFader.Hide(0f);

        DeactivateGameplayObjects();
        DestroyAllBlocks();

        musicStarted = false;
    }

    public void ShowGamePanel()
    {
        CurrentState = GameState.InGame;

        mainMenuFader.Hide();
        gamePanelFader.Show();
        gameOverFader.Hide();

        player.SetActive(true);
        ball.SetActive(true);

        isGameRunning = true;
        StartCoroutine(SpawnBlocksWhileActive());
    }

    private void ShowGameOverPanel()
    {
        CurrentState = GameState.GameOver;
        isGameRunning = false;

        mainMenuFader.Hide();
        gamePanelFader.Hide();
        gameOverFader.Show();

        DeactivateGameplayObjects();
        DestroyAllBlocks();
    }

    private void DeactivateGameplayObjects()
    {
        if (player != null) player.SetActive(false);
        if (ball != null) ball.SetActive(false);
    }

    private void DestroyAllBlocks()
    {
        foreach (var block in GameObject.FindGameObjectsWithTag("Block"))
            Destroy(block);
    }

    // ====== GAME FLOW ======
    public void GameStart()
    {
        ShowGamePanel();

        player.GetComponent<Player>().hasGameStarted = true;
        ball.GetComponent<Ball>().hasGameStarted = true;

        if (!musicStarted && MusicManager.instance != null)
        {
            MusicManager.instance.StartMusic();
            musicStarted = true;
        }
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

        // Shadow effect
        if (shadowPrefab != null)
        {
            GameObject tempShadow = Instantiate(
                shadowPrefab,
                currentBlock.transform.position + shadowPrefab.transform.position,
                Quaternion.identity
            );
            Destroy(tempShadow, 3f);
        }

        score += combo;
        scoreText.text = score.ToString();
        scoreText.transform.DOPunchScale(Vector3.one * 0.3f, 0.2f, 5, 0.8f);

        comboTextEffect?.ShowCombo(combo);
    }

    // ====== DIAMOND MANAGEMENT ======
    public void UpdateDiamond()
    {
        runDiamonds++;
        totalDiamonds++;

        runDiamondText.text = runDiamonds.ToString();
        totalDiamondText.text = totalDiamonds.ToString();

        PlayerPrefs.SetInt(KEY_DIAMONDS, totalDiamonds);
        PlayerPrefs.Save();
    }

    // ====== GAME OVER ======
    public void GameOver()
    {
        if (SoundManager.instance != null)
            SoundManager.instance.PlayGameOverSound();

        var cameraFollow = GameObject.FindGameObjectWithTag("MainCamera")?.GetComponent<CameraFollow>();
        if (cameraFollow != null)
            cameraFollow.canFollow = false;

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt(KEY_HIGHSCORE, highScore);
            PlayerPrefs.Save();
        }

        StartCoroutine(GameOverCinematic());
    }

    private IEnumerator GameOverCinematic()
    {
        Time.timeScale = 0.2f;
        yield return new WaitForSecondsRealtime(0.3f);
        Time.timeScale = 1f;

        ShowGameOverPanel();

        // Animate final score
        finalScoreText.text = "SCORE : 0";
        DOTween.To(() => 0, x => finalScoreText.text = $"SCORE : {x}", score, 1f);

        finalHighScoreText.text = $"BEST : {highScore}";
        finalTotalDiamondText.text = totalDiamonds.ToString();

        if (MusicManager.instance != null)
            MusicManager.instance.StopMusic();
    }

    // ====== RESTART / QUIT ======
    public void GameRestart()
    {
        SoundManager.instance?.PlayButtonClickSound();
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
        while (isGameRunning)
        {
            SpawnBlock();
            yield return new WaitForSeconds(1f);
        }
    }

    public void SpawnBlock()
    {
        if (blockPrefab == null) return;

        startPos += offset;
        GameObject tempBlock = Instantiate(blockPrefab);

        float xPos = Random.Range(-8f, 8f);
        tempBlock.transform.position = startPos + new Vector3(xPos, 0, 0);
        tempBlock.GetComponent<Block>()?.SubscribeToMethod();
    }
}
