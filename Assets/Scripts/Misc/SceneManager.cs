using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManager : MonoBehaviour
{
    public static SceneManager Instance { get; private set; }
    public static event UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene, LoadSceneMode> sceneLoaded
    {
        add { UnityEngine.SceneManagement.SceneManager.sceneLoaded += value; }
        remove { UnityEngine.SceneManagement.SceneManager.sceneLoaded -= value; }
    }

    [Header("Settings")]
    [SerializeField] private string loadingSceneName = "Loading";

    public bool IsLoading { get; private set; }
    public event System.Action<float> OnLoadProgress;
    public event System.Action<string> OnSceneLoaded;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Load a scene by name (async, no loading screen).
    /// </summary>
    public static void LoadScene(string sceneName, System.Action onComplete = null)
    {
        if (Instance == null)
        {
            UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene, LoadSceneMode> onSceneLoaded = null;
            onSceneLoaded = (scene, _) =>
            {
                if (scene.name != sceneName) return;

                UnityEngine.SceneManagement.SceneManager.sceneLoaded -= onSceneLoaded;
                onComplete?.Invoke();
            };

            UnityEngine.SceneManagement.SceneManager.sceneLoaded += onSceneLoaded;
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
            return;
        }

        Instance.LoadSceneInternal(sceneName, onComplete);
    }

    public static void ReloadCurrentScene(System.Action onComplete = null)
    {
        string current = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        LoadScene(current, onComplete);
    }

    public static UnityEngine.SceneManagement.Scene GetActiveScene()
    {
        return UnityEngine.SceneManagement.SceneManager.GetActiveScene();
    }

    private void LoadSceneInternal(string sceneName, System.Action onComplete)
    {
        if (IsLoading) return;
        StartCoroutine(LoadSceneRoutine(sceneName, onComplete));
    }

    private IEnumerator LoadSceneRoutine(string sceneName, System.Action onComplete)
    {
        IsLoading = true;
        AsyncOperation operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);
        if (operation == null)
        {
            IsLoading = false;
            yield break;
        }

        while (!operation.isDone)
        {
            OnLoadProgress?.Invoke(operation.progress);
            yield return null;
        }

        OnLoadProgress?.Invoke(1f);
        IsLoading = false;
        OnSceneLoaded?.Invoke(sceneName);
        onComplete?.Invoke();
    }
}