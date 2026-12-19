using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Gameplay")]
    public int maxLives = 3;
    public Transform playerTransform;
    public GameObject mobPrefab;
    public float spawnInterval = 2f;
    public float spawnZ = 18f;
    public float spawnRangeX = 6.5f;

    [Header("UI")]
    public Text livesText;
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public Slider musicSlider;
    public Toggle musicToggle;
    public Slider sfxSlider;
    public Toggle sfxToggle;

    public bool IsPaused { get; private set; }
    public bool IsGameOver { get; private set; }

    private int lives;
    private float spawnTimer;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        lives = maxLives;
        UpdateLivesUI();

        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);

        SetupAudioUI();
    }

    private void Update()
    {
        if (IsGameOver)
            return;

        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame)
            TogglePause();

        if (IsPaused)
            return;

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnMob();
        }
    }

    private void SpawnMob()
    {
        Vector3 pos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0.75f, spawnZ);
        GameObject mobObj = Instantiate(mobPrefab, pos, Quaternion.identity);
        if (mobObj.TryGetComponent<Mob>(out var mob))
            mob.Init(playerTransform);
    }

    public void DamagePlayer()
    {
        if (IsGameOver)
            return;

        lives = Mathf.Max(0, lives - 1);
        UpdateLivesUI();

        if (lives <= 0)
        {
            IsGameOver = true;
            IsPaused = false;
            Time.timeScale = 0f;
            pausePanel.SetActive(false);
            gameOverPanel.SetActive(true);
        }
    }

    public void TogglePause()
    {
        if (IsGameOver)
            return;

        IsPaused = !IsPaused;
        Time.timeScale = IsPaused ? 0f : 1f;
        pausePanel.SetActive(IsPaused);
        AudioManager.Instance.PlayClick();
    }

    public void RestartGame()
    {
        AudioManager.Instance.PlayClick();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdateLivesUI()
    {
        livesText.text = $"Жизни: {lives}";
    }

    private void SetupAudioUI()
    {
        var am = AudioManager.Instance;

        musicSlider.SetValueWithoutNotify(am.MusicVolume);
        musicSlider.onValueChanged.AddListener(am.SetMusicVolume);

        musicToggle.SetIsOnWithoutNotify(am.MusicOn);
        musicToggle.onValueChanged.AddListener(OnMusicToggleChanged);

        sfxSlider.SetValueWithoutNotify(am.SfxVolume);
        sfxSlider.onValueChanged.AddListener(am.SetSfxVolume);

        sfxToggle.SetIsOnWithoutNotify(am.SfxOn);
        sfxToggle.onValueChanged.AddListener(OnSfxToggleChanged);
    }

    private void OnMusicToggleChanged(bool isOn)
    {
        AudioManager.Instance.SetMusicOn(isOn);
        AudioManager.Instance.PlayClick();
    }

    private void OnSfxToggleChanged(bool isOn)
    {
        AudioManager.Instance.SetSfxOn(isOn);
        AudioManager.Instance.PlayClick();
    }

    private void OnDestroy()
    {
        if (AudioManager.Instance != null)
        {
            musicSlider.onValueChanged.RemoveListener(AudioManager.Instance.SetMusicVolume);
            sfxSlider.onValueChanged.RemoveListener(AudioManager.Instance.SetSfxVolume);
        }
        musicToggle.onValueChanged.RemoveListener(OnMusicToggleChanged);
        sfxToggle.onValueChanged.RemoveListener(OnSfxToggleChanged);

        if (Instance == this)
            Instance = null;
    }
}
