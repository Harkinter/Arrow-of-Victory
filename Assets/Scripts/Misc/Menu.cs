using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class Menu : MonoBehaviour
{
    public const int TeamCapacity = 4;
    private const string OverworldSceneName = "Overworld";

    public static Menu Instance { get; private set; }

    private readonly List<CreatureEntry> _creatures = new();
    private Vector2 _scrollPosition;
    private bool _inventoryOpen;
    private GUIStyle _buttonStyle;
    private GUIStyle _labelStyle;
    private GUIStyle _titleStyle;

    private int TeamCount
    {
        get
        {
            int count = 0;
            foreach (CreatureEntry entry in _creatures)
            {
                if (entry.IsOnTeam && entry.Creature != null)
                {
                    count++;
                }
            }

            return count;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureInstance()
    {
        if (Instance != null)
        {
            return;
        }

        new GameObject(nameof(Menu)).AddComponent<Menu>();
    }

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

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != OverworldSceneName)
        {
            _inventoryOpen = false;
            return;
        }

        if (Input.GetKeyDown(KeyCode.I))
        {
            _inventoryOpen = !_inventoryOpen;
        }
        else if (_inventoryOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            _inventoryOpen = false;
        }
    }

    public bool AddCapturedEnemy(GameObject capturedEnemy)
    {
        if (capturedEnemy == null)
        {
            Debug.LogError("Cannot add a null enemy to the creature inventory.", this);
            return false;
        }

        if (!capturedEnemy.TryGetComponent(out Combatant enemyCombatant))
        {
            Debug.LogError("Cannot add an enemy without a Combatant component to the creature inventory.", capturedEnemy);
            return false;
        }

        if (enemyCombatant._faction != Faction.enemy)
        {
            Debug.LogError("Only enemy combatants can be converted into inventory creatures.", capturedEnemy);
            return false;
        }

        GameObject creature = Instantiate(capturedEnemy);
        creature.name = capturedEnemy.name;
        creature.GetComponent<Combatant>()._faction = Faction.player;
        creature.SetActive(false);
        DontDestroyOnLoad(creature);
        _creatures.Add(new CreatureEntry(creature));
        return true;
    }

    public List<GameObject> GetTeamMembers()
    {
        List<GameObject> team = new(TeamCount);
        foreach (CreatureEntry entry in _creatures)
        {
            if (entry.IsOnTeam && entry.Creature != null)
            {
                team.Add(entry.Creature);
            }
        }

        return team;
    }

    private void OnGUI()
    {
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != OverworldSceneName)
        {
            return;
        }

        if (_buttonStyle == null)
        {
            _buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 18,
                fixedHeight = 44
            };
            _labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18
            };
            _titleStyle = new GUIStyle(_labelStyle)
            {
                fontSize = 24,
                fontStyle = FontStyle.Bold
            };
        }

        if (!_inventoryOpen)
        {
            if (GUI.Button(new Rect(12, 12, 300, 56), "Creature Inventory", _buttonStyle))
            {
                _inventoryOpen = true;
            }

            return;
        }

        float width = Mathf.Min(920, Screen.width - 32);
        float height = Mathf.Min(680, Screen.height - 32);
        GUILayout.BeginArea(new Rect((Screen.width - width) / 2, (Screen.height - height) / 2, width, height), GUI.skin.window);
        GUILayout.BeginHorizontal();
        GUILayout.Label("Creature Inventory", _titleStyle);
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("Close", _buttonStyle, GUILayout.Width(100)))
        {
            _inventoryOpen = false;
        }
        GUILayout.EndHorizontal();
        GUILayout.Label($"Team: {TeamCount}/{TeamCapacity}", _labelStyle);

        if (_creatures.Count == 0)
        {
            GUILayout.Label("No creatures in your inventory.", _labelStyle);
        }
        else
        {
            _scrollPosition = GUILayout.BeginScrollView(_scrollPosition);
            for (int i = 0; i < _creatures.Count; i++)
            {
                DrawCreatureEntry(i, _creatures[i]);
            }
            GUILayout.EndScrollView();
        }

        GUILayout.EndArea();
    }

    private void DrawCreatureEntry(int index, CreatureEntry entry)
    {
        if (entry.Creature == null)
        {
            RemoveCreatureAt(index);
            return;
        }

        GUILayout.BeginVertical(GUI.skin.box);
        if (!entry.Creature.TryGetComponent(out Combatant combatant))
        {
            GUILayout.Label($"{entry.Creature.name} has no Combatant component.", _labelStyle);
            GUILayout.EndVertical();
            return;
        }

        GUILayout.BeginHorizontal();
        GUILayout.Label(entry.Creature.name + (entry.IsOnTeam ? "  [Team]" : ""), _labelStyle);
        GUILayout.FlexibleSpace();
        if (GUILayout.Button(entry.ShowDetails ? "Hide details" : "Inspect", _buttonStyle, GUILayout.Width(130)))
        {
            entry.ShowDetails = !entry.ShowDetails;
        }

        if (entry.IsOnTeam)
        {
            if (GUILayout.Button("Remove from team", _buttonStyle, GUILayout.Width(180)))
            {
                entry.IsOnTeam = false;
            }
        }
        else
        {
            bool wasEnabled = GUI.enabled;
            GUI.enabled = TeamCount < TeamCapacity;
            if (GUILayout.Button("Add to team", _buttonStyle, GUILayout.Width(140)))
            {
                entry.IsOnTeam = true;
            }
            GUI.enabled = wasEnabled;
        }

        if (GUILayout.Button("Remove permanently", _buttonStyle, GUILayout.Width(210)))
        {
            RemoveCreatureAt(index);
        }
        GUILayout.EndHorizontal();

        if (entry.ShowDetails)
        {
            GUILayout.Label($"Health: {combatant._maxHealth}   Defense: {combatant._defense}   Initiative: {combatant._initiative}", _labelStyle);
            if (combatant._actions == null || combatant._actions.Count == 0)
            {
                GUILayout.Label("Actions: None", _labelStyle);
            }
            else
            {
                StringBuilder actions = new("Actions: ");
                for (int i = 0; i < combatant._actions.Count; i++)
                {
                    if (i > 0)
                    {
                        actions.Append(", ");
                    }

                    actions.Append(combatant._actions[i] != null ? combatant._actions[i]._name : "Unknown");
                }

                GUILayout.Label(actions.ToString(), _labelStyle);
            }
        }

        GUILayout.EndVertical();
    }

    private void RemoveCreatureAt(int index)
    {
        CreatureEntry entry = _creatures[index];
        _creatures.RemoveAt(index);
        if (entry.Creature != null)
        {
            Destroy(entry.Creature);
        }
    }

    private sealed class CreatureEntry
    {
        public readonly GameObject Creature;
        public bool IsOnTeam;
        public bool ShowDetails;

        public CreatureEntry(GameObject creature)
        {
            Creature = creature;
        }
    }
}
