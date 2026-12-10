using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CombatBridge : MonoBehaviour
{
    private const string CombatSceneName = "Combat Theatre";
    private const string OverworldSceneName = "Overworld";
    public static CombatBridge Instance { get; private set; }


    public List<GameObject> _toCombat = new();
    private bool _isLoadingScene;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        SceneManager.sceneLoaded -= OnCombatLoaded;
        SceneManager.sceneLoaded -= OnOverworldLoaded;
        Instance = null;
    }

    private void Start()
    {
        StartCombat();
    }

    // Start of Combat

    public void StartCombat() // Begin transition to combat
    {
        if (_isLoadingScene || SceneManager.GetActiveScene().name == CombatSceneName) return;

        SceneManager.LoadScene(CombatSceneName);
        _isLoadingScene = true;
        SceneManager.sceneLoaded += OnCombatLoaded;
    }

    private void OnCombatLoaded(Scene scene, LoadSceneMode mode) // Begin combat after transition
    {
        if (scene.name != CombatSceneName) return;

        _isLoadingScene = false;
        SceneManager.sceneLoaded -= OnCombatLoaded;
    }

    // End of Combat

    public void EndCombat() // Begin transition to overworld
    {
        if (_isLoadingScene || SceneManager.GetActiveScene().name == OverworldSceneName) return;

        _isLoadingScene = true;
        SceneManager.LoadScene(OverworldSceneName);
        SceneManager.sceneLoaded += OnOverworldLoaded;
    }

    private void OnOverworldLoaded(Scene scene, LoadSceneMode mode) // Activate overworld after transition
    {
        if (scene.name != OverworldSceneName) return;

        _isLoadingScene = false;
        SceneManager.sceneLoaded -= OnOverworldLoaded;
    }
}
