using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class CombatManager : MonoBehaviour
{
    [Header("Spawns")]
    [SerializeField] private List<Transform> _playerSpawnPoints = new(4);
    [SerializeField] private List<Transform> _enemySpawnPoints = new(4);

    [Header("UI")]
    [SerializeField] private Button[] _uiSlots = new Button[4];

    private readonly List<GameObject> _inCombat = new();
    private CombatBridge BridgeInstance => CombatBridge.Instance;
    private int _nextInOrder;
    private TaskCompletionSource<Action> _actionChoice;
    private TaskCompletionSource<Combatant> _targetChoice;
    private List<Combatant> _validTargets = new();

    private async void Start()
    {
        SpawnCombatants();
        Refresh();
        await TurnHandler();
    }

    // Combat handlers
    private async Task TurnHandler()
    {
        while (_inCombat.Count > 0)
        {
            if (_inCombat == null) { Refresh(); continue; }
            _nextInOrder %= _inCombat.Count;
            if (!_inCombat[_nextInOrder].TryGetComponent(out Combatant combatant)) continue;

            (Action, Combatant) turnAction = combatant._controlType switch
            {
                ControlType.player => await WaitForPlayerInput(combatant),
                ControlType.artificial => await GetArtificialAction(combatant),
                _ => (null, null)
            };

            if (turnAction.Item1 != null && turnAction.Item2 != null)
            {
                Cast(turnAction.Item1, turnAction.Item2);
            }

            CheckVictory();

            _nextInOrder++;
            await Task.Yield();
        }
    }
    private async Task<(Action, Combatant)> GetArtificialAction(Combatant actor)
    {
        await Task.Yield();

        if (actor._actions.Count == 0)
        {
            return (null, null);
        }

        Action action = actor._actions[Random.Range(0, actor._actions.Count)];
        List<Combatant> validTargets = GetValidTargets(actor, action);
        if (validTargets.Count == 0)
        {
            return (null, null);
        }

        Combatant target = validTargets[Random.Range(0, validTargets.Count)];
        return (action, target);
    }
    private void Refresh()
    {
        _inCombat.Sort((left, right) => right.GetComponent<Combatant>()._initiative.CompareTo(left.GetComponent<Combatant>()._initiative));
    }
    private void SpawnCombatants()
    {
        int playerPos = 0;
        int enemyPos = 0;

        foreach (GameObject o in BridgeInstance._toCombat)
        {
            if (!o.TryGetComponent(out Combatant oc))
            {
                Debug.LogError("Attempted to spawn object with no Combatant component", o);
                return;
            }

            switch (oc._faction)
            {
                case Faction.player:
                    var oip = Instantiate(o);
                    oip.transform.position = _playerSpawnPoints[playerPos].transform.position;
                    oip.GetComponentInChildren<SpriteRenderer>().gameObject.transform.rotation = _playerSpawnPoints[playerPos].transform.rotation;
                    _inCombat.Add(oip);
                    playerPos++;
                    break;
                case Faction.enemy:
                    var oie = Instantiate(o);
                    oie.transform.position = _enemySpawnPoints[enemyPos].transform.position;
                    oie.GetComponentInChildren<SpriteRenderer>().gameObject.transform.rotation = _enemySpawnPoints[enemyPos].transform.rotation;
                    _inCombat.Add(oie);
                    enemyPos++;
                    break;
                default:
                    Debug.LogError("Unknown faction has been attempted to spawn");
                    break;
            }
        }
    }
    private void CheckVictory()
    {
        int allyCount = 0;
        int enemyCount = 0;
        foreach (GameObject o in _inCombat)
        {
            if (o.TryGetComponent(out Combatant c))
            {
                switch (c._faction)
                {
                    case Faction.player:
                        allyCount++;
                        break;
                    case Faction.enemy:
                        enemyCount++;
                        break;
                }
            }
        }
        if (enemyCount <= 0) CombatBridge.Instance.EndCombat();
        else if (allyCount <= 0) CombatBridge.Instance.EndCombat();
    }


    // Action handlers
    public void Cast(Action action, Combatant target)
    {
        switch (action._actionType)
        {
            case ActionType.attack:
                Attack(target, action._power);
                break;
            case ActionType.heal:
                Heal(target, action._power);
                break;
        }
    }
    public void Attack(Combatant target, int amount)
    {
        Debug.Log(amount);
        if (target._currentHealth + target._defense <= amount)
        {
            _inCombat.Remove(target.gameObject);
            Destroy(target.gameObject);
            Refresh();
        }
        else target._currentHealth -= amount;
        target.healthVisual.text = $"{target._currentHealth}/{target._maxHealth}";
    }
    public void Heal(Combatant target, int amount)
    {
        if (target._currentHealth + amount > target._maxHealth)
        {
            target._currentHealth = target._maxHealth;
        }
        else target._currentHealth += amount;
        target.healthVisual.text = $"{target._currentHealth}/{target._maxHealth}";
    }

    // UI
    public async Task<(Action, Combatant)> WaitForPlayerInput(Combatant actor)
    {
        if (actor._actions.Count == 0)
        {
            Debug.LogWarning($"{actor.name} has no actions.", actor);
            return (null, null);
        }

        _actionChoice = new TaskCompletionSource<Action>();
        ActionsToPlayer(actor._actions);

        Action action = await _actionChoice.Task;

        _validTargets = GetValidTargets(actor, action);
        if (_validTargets.Count == 0)
        {
            Debug.LogWarning($"{actor.name} has no valid targets for {action._name}.", actor);
            return (null, null);
        }

        _targetChoice = new TaskCompletionSource<Combatant>();
        TargetsToPlayer(_validTargets);
        Combatant target = await _targetChoice.Task;

        foreach (Button button in _uiSlots) button.interactable = false;

        return (action, target);
    }
    public void SelectAction(Action action)
    {
        _actionChoice.TrySetResult(action);
    }
    public void SelectTarget(Combatant target)
    {
        if (_validTargets.Contains(target))
        {
            _targetChoice.TrySetResult(target);
        }
    }
    private List<Combatant> GetValidTargets(Combatant actor, Action action)
    {
        List<Combatant> targets = new();
        foreach (GameObject combatantObject in _inCombat)
        {
            Combatant combatant = combatantObject.GetComponent<Combatant>();
            bool isFriendly = combatant._faction == actor._faction;
            bool matchesTargetable = action._targetable == Targetable.ally ? isFriendly : !isFriendly;

            if (matchesTargetable)
            {
                targets.Add(combatant);
            }
        }

        return targets;
    }
    private void ActionsToPlayer(List<Action> actions)
    {
        if (actions.Count > _uiSlots.Length)
        {
            Debug.LogError("Illegal amount of actions", this);
        }

        for (int i = 0; i < _uiSlots.Length; i++)
        {
            bool hasAction = i < actions.Count;
            SetSlot(i, hasAction ? actions[i]._name : string.Empty, hasAction);

            if (hasAction)
            {
                Action action = actions[i];
                _uiSlots[i].onClick.AddListener(() => SelectAction(action));
            }
        }
    }
    private void TargetsToPlayer(List<Combatant> targets)
    {
        for (int i = 0; i < _uiSlots.Length; i++)
        {
            bool hasTarget = i < targets.Count;
            Combatant target = hasTarget ? targets[i] : null;
            string targetName = hasTarget ? target._characterName : string.Empty;

            SetSlot(i, targetName, hasTarget);

            if (hasTarget)
            {
                _uiSlots[i].onClick.AddListener(() => SelectTarget(target));
            }
        }
    }
    private void SetSlot(int index, string label, bool interactable)
    {
        Button slot = _uiSlots[index];
        slot.GetComponentInChildren<Text>().text = label;
        slot.onClick.RemoveAllListeners();
        slot.interactable = interactable;
    }
}
