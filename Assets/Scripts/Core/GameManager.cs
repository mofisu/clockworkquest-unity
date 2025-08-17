using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    public Transform playerSpawn;
    public GameObject playerPrefab;
    public Text scoreText; // Optional UI

    int score = 0;
    GameObject player;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        EnsurePlayer();
        UpdateScoreUI();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Rehook spawn after scene changes
        playerSpawn = GameObject.FindWithTag("Respawn")?.transform;
        EnsurePlayer();
    }

    void EnsurePlayer()
    {
        if (player == null)
        {
            if (playerPrefab != null) player = Instantiate(playerPrefab);
            else player = GameObject.FindWithTag("Player");
        }
        RespawnPlayer();
    }

    public void AddScore(int v)
    {
        score += v;
        UpdateScoreUI();
    }

    public void RespawnPlayer()
    {
        if (player == null) return;
        Vector3 spawnPos = playerSpawn ? playerSpawn.position : Vector3.zero;
        player.transform.position = spawnPos;
        var rb = player.GetComponent<Rigidbody2D>();
        if (rb) rb.linearVelocity = Vector2.zero; // Prevent chain deaths
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void UpdateScoreUI()
    {
        if (scoreText) scoreText.text = $"Score: {score}";
    }
}