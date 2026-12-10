using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Keeps captured creatures between scenes and draws the overworld inventory UI.
/// </summary>
public class Menu : MonoBehaviour
{
    /// <summary>The maximum number of creatures that can be assigned to the team.</summary>
    public const int TeamCapacity = 4;
    private const string OverworldSceneName = "Overworld";
    private const float CreatureIconSize = 64f;
#if UNITY_EDITOR
    private const string TestSlimePrefabPath = "Assets/Objects/Combat/Slime.prefab";
    private const string TestKoboldPrefabPath = "Assets/Art/Prefabs/Kobold.prefab";
#endif

    /// <summary>The active menu instance used by other gameplay systems.</summary>
    public static Menu Instance { get; private set; }

    // Each entry owns a persistent creature clone and its inventory-only UI state.
    private readonly List<CreatureEntry> _creatures = new();
    // Loaded from Assets/Resources/Actions so players can assign existing action assets.
    private readonly List<Action> _availableActions = new();
    private Vector2 _scrollPosition;
    private bool _inventoryOpen;
    private GUIStyle _buttonStyle;
    private GUIStyle _labelStyle;
    private GUIStyle _titleStyle;

    /// <summary>Gets the number of valid creatures currently assigned to the team.</summary>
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
    /// <summary>Creates the persistent menu if the scene did not provide one.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureInstance()
    {
        if (Instance != null)
        {
            return;
        }

        new GameObject(nameof(Menu)).AddComponent<Menu>();
    }
    /// <summary>Enforces the singleton and loads the action assets available for skill editing.</summary>
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        _availableActions.AddRange(Resources.LoadAll<Action>("Actions"));


        // TEST START: Add test creatures to the inventory when starting in the overworld scene. TEST WAS CREATED FOR DEMO PURPOSES AND SHOULD BE REMOVED OR REPLACED WITH A PROPER ENCOUNTER SYSTEM.
#if UNITY_EDITOR
        AddEditorTestCreatures();
#endif
    }

#if UNITY_EDITOR
    /// <summary>Adds sample Slime and Kobold entries while running in the Unity Editor.</summary>
    private void AddEditorTestCreatures()
    {
        GameObject slimePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(TestSlimePrefabPath);
        GameObject koboldPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(TestKoboldPrefabPath);
        SpriteRenderer slimeRenderer = slimePrefab != null ? slimePrefab.GetComponentInChildren<SpriteRenderer>(true) : null;
        SpriteRenderer koboldRenderer = koboldPrefab != null ? koboldPrefab.GetComponentInChildren<SpriteRenderer>(true) : null;

        if (slimePrefab == null || !slimePrefab.TryGetComponent(out Combatant slimeCombatant) ||
            slimeCombatant._faction != Faction.enemy || slimeRenderer == null || slimeRenderer.sprite == null ||
            koboldRenderer == null || koboldRenderer.sprite == null)
        {
            Debug.LogError("Could not load valid Slime and Kobold prefabs for the inventory test entries.", this);
            return;
        }

        AddCapturedEnemy(slimePrefab);

        GameObject koboldTestCreature = Instantiate(slimePrefab);
        koboldTestCreature.name = "Kobold";
        koboldTestCreature.GetComponentInChildren<SpriteRenderer>(true).sprite = koboldRenderer.sprite;
        koboldTestCreature.SetActive(false);
        AddCapturedEnemy(koboldTestCreature);
        Destroy(koboldTestCreature);
    }
#endif

    /// <summary>Clears the singleton reference when this menu is destroyed.</summary>
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    //TEST END

    /// <summary>
    /// Toggles the inventory with I and closes it with Escape, only in the overworld.
    /// </summary>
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

    /// <summary>
    /// Clones a captured enemy into the persistent inventory and changes its faction to player.
    /// </summary>
    /// <param name="capturedEnemy">The captured enemy to add.</param>
    /// <returns>True if the enemy was added successfully; otherwise, false.</returns>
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
        // Keep the captured appearance in the inventory even though the clone is inactive.
        SpriteRenderer spriteRenderer = creature.GetComponentInChildren<SpriteRenderer>(true);
        Sprite icon = spriteRenderer != null ? spriteRenderer.sprite : null;
        creature.SetActive(false);
        DontDestroyOnLoad(creature);
        _creatures.Add(new CreatureEntry(creature, icon));
        return true;
    }

    /// <summary>
    /// Gets the valid creatures currently assigned to the team.
    /// </summary>
    /// <returns>A list of GameObjects representing the team members.</returns>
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

    /// <summary>
    /// Draws the inventory button or, while open, the inventory panel and creature entries.
    /// </summary>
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
                int creatureCount = _creatures.Count;
                DrawCreatureEntry(i, _creatures[i]);
                if (_creatures.Count < creatureCount)
                {
                    // Revisit this index because removing an entry shifts the next one into its place.
                    i--;
                }
            }
            GUILayout.EndScrollView();
        }

        GUILayout.EndArea();
    }
    /// <summary>Draws a creature's artwork and reveals its management controls on demand.</summary>
    /// <param name="index">The creature's position in the inventory list.</param>
    /// <param name="entry">The creature entry to draw.</param>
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
        if (entry.Icon != null)
        {
            DrawCreatureIcon(entry.Icon);
        }

        GUILayout.BeginVertical();
        GUILayout.BeginHorizontal();
        GUILayout.Label(entry.Creature.name + (entry.IsOnTeam ? "  [Team]" : ""), _labelStyle);
        GUILayout.FlexibleSpace();
        if (GUILayout.Button(entry.ShowManagement ? "Close" : "Manage", _buttonStyle, GUILayout.Width(130)))
        {
            entry.ShowManagement = !entry.ShowManagement;
            if (!entry.ShowManagement)
            {
                entry.ShowSkills = false;
            }
        }
        GUILayout.EndHorizontal();

        if (entry.ShowManagement)
        {
            GUILayout.BeginHorizontal();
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
                // Close the nested layout groups before returning from this row.
                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
                return;
            }

            if (GUILayout.Button(entry.ShowSkills ? "Hide skills" : "Edit skills", _buttonStyle, GUILayout.Width(150)))
            {
                entry.ShowSkills = !entry.ShowSkills;
            }
            GUILayout.EndHorizontal();

            GUILayout.Label($"Health: {combatant._maxHealth}   Defense: {combatant._defense}   Initiative: {combatant._initiative}", _labelStyle);

            if (entry.ShowSkills)
            {
                DrawCreatureSkills(combatant);
            }
        }

        GUILayout.EndVertical();
        GUILayout.EndHorizontal();
        GUILayout.EndVertical();
    }

    /// <summary>Shows assigned skills and lets the player add or remove available action assets.</summary>
    /// <param name="combatant">The creature whose action list is being edited.</param>
    private void DrawCreatureSkills(Combatant combatant)
    {
        GUILayout.BeginVertical(GUI.skin.box);
        GUILayout.Label("Assigned skills", _labelStyle);
        if (combatant._actions == null || combatant._actions.Count == 0)
        {
            GUILayout.Label("None", _labelStyle);
        }
        else
        {
            for (int i = 0; i < combatant._actions.Count; i++)
            {
                Action action = combatant._actions[i];
                GUILayout.BeginHorizontal();
                GUILayout.Label(action != null ? action._name : "Unknown", _labelStyle);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Remove", _buttonStyle, GUILayout.Width(120)))
                {
                    combatant._actions.RemoveAt(i);
                    i--;
                }
                GUILayout.EndHorizontal();
            }
        }

        GUILayout.Label("Available skills", _labelStyle);
        if (_availableActions.Count == 0)
        {
            GUILayout.Label("No skills are available.", _labelStyle);
        }
        else
        {
            foreach (Action action in _availableActions)
            {
                if (action == null)
                {
                    continue;
                }

                bool isAssigned = combatant._actions != null && combatant._actions.Contains(action);
                GUILayout.BeginHorizontal();
                GUILayout.Label(action._name, _labelStyle);
                GUILayout.FlexibleSpace();
                bool wasEnabled = GUI.enabled;
                // Prevent adding an action that is already in this creature's list.
                GUI.enabled = !isAssigned;
                if (GUILayout.Button(isAssigned ? "Added" : "Add", _buttonStyle, GUILayout.Width(120)) && !isAssigned)
                {
                    if (combatant._actions == null)
                    {
                        combatant._actions = new List<Action>();
                    }
                    combatant._actions.Add(action);
                }
                GUI.enabled = wasEnabled;
                GUILayout.EndHorizontal();
            }
        }

        GUILayout.EndVertical();
    }

    /// <summary>Draws only the sprite's slice from its texture, scaled to fit the inventory icon area.</summary>
    /// <param name="sprite">The captured creature's sprite.</param>
    private static void DrawCreatureIcon(Sprite sprite)
    {
        Rect bounds = GUILayoutUtility.GetRect(
            CreatureIconSize,
            CreatureIconSize,
            GUILayout.Width(CreatureIconSize),
            GUILayout.Height(CreatureIconSize));

        Rect spriteRect = sprite.textureRect;
        Texture texture = sprite.texture;
        // GUI.DrawTextureWithTexCoords expects normalized coordinates for the sprite's texture slice.
        Rect textureCoordinates = new(
            spriteRect.x / texture.width,
            spriteRect.y / texture.height,
            spriteRect.width / texture.width,
            spriteRect.height / texture.height);

        float scale = Mathf.Min(bounds.width / spriteRect.width, bounds.height / spriteRect.height);
        float width = spriteRect.width * scale;
        float height = spriteRect.height * scale;
        Rect imageRect = new(
            bounds.x + (bounds.width - width) / 2,
            bounds.y + (bounds.height - height) / 2,
            width,
            height);
        GUI.DrawTextureWithTexCoords(imageRect, texture, textureCoordinates);
    }

    /// <summary>Removes an inventory entry and destroys its persistent creature clone.</summary>
    /// <param name="index">The creature's position in the inventory list.</param>
    private void RemoveCreatureAt(int index)
    {
        CreatureEntry entry = _creatures[index];
        _creatures.RemoveAt(index);
        if (entry.Creature != null)
        {
            Destroy(entry.Creature);
        }
    }

    /// <summary>
    /// Stores a creature clone alongside its icon and inventory panel state.
    /// </summary>
    private sealed class CreatureEntry
    {
        public readonly GameObject Creature;
        public readonly Sprite Icon;
        public bool IsOnTeam;
        public bool ShowManagement;
        public bool ShowSkills;

        public CreatureEntry(GameObject creature, Sprite icon)
        {
            Creature = creature;
            Icon = icon;
        }
    }
}
