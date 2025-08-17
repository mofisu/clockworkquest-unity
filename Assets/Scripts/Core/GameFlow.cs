// Assets/Scripts/Core/GameFlow.cs
// Why: Minimal scene/respawn orchestration.
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlow : MonoBehaviour
{
    public static GameFlow Instance { get; private set; }

    public Transform playerSpawn;
    public GameObject playerPrefab;

    GameObject _player;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnLoaded;
    }

    void Start() { EnsurePlayer(); }

    void OnLoaded(Scene s, LoadSceneMode m)
    {
        playerSpawn = GameObject.FindWithTag("Respawn")?.transform;
        EnsurePlayer();
        RespawnPlayer();
    }

    void EnsurePlayer()
    {
        if (_player == null)
        {
            _player = GameObject.FindWithTag("Player");
            if (_player == null && playerPrefab != null) _player = Instantiate(playerPrefab);
        }
    }

    public void RespawnPlayer()
    {
        if (_player == null) return;
        var spawn = playerSpawn ? playerSpawn.position : Vector3.zero;
        _player.transform.position = spawn;
        var rb = _player.GetComponent<Rigidbody2D>();
        if (rb) rb.linearVelocity = Vector2.zero;
        var hp = _player.GetComponent<Health>();
        if (hp) hp.ResetHP();
    }

    public void RestartLevel() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    public void CompleteLevel()
    {
        // Keep linear for now; adjust later per concept.
        int idx = SceneManager.GetActiveScene().buildIndex;
        int next = idx + 1;
        if (next < SceneManager.sceneCountInBuildSettings) SceneManager.LoadScene(next);
        else Debug.Log("Game complete");
    }
}