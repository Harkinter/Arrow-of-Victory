using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CombatBridge : MonoBehaviour
{
    private const string CombatSceneName = "Combat Theatre";
    private const string OverworldSceneName = "Overworld";
    public static CombatBridge Instance { get; private set; }


    public List<GameObject> _toCombat = new();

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
        if (Instance == this) Instance = null;
    }

    public void StartCombat(List<GameObject> combatants)
    {
        _toCombat.AddRange(combatants);
        if (SceneManager.GetActiveScene().name == CombatSceneName) return;
        SceneManager.LoadScene(CombatSceneName);
    }
    public void EndCombat(bool win)
    {
        if (SceneManager.GetActiveScene().name == OverworldSceneName) return;
        SceneManager.LoadScene(OverworldSceneName, () =>
        {
            _toCombat.Clear();
            if (win) SaveStateManager.Instance.RestoreWorld();
            else SaveStateManager.Instance.DestroyWorld();
        });
    }
}
