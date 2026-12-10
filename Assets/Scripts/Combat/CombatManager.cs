using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CombatManager : MonoBehaviour
{
    [Header("Spawns")]
    [SerializeField] private List<Transform> _playerSpawnPoints = new(4);
    [SerializeField] private List<Transform> _enemySpawnPoints = new(4);
    [Header("UI")]
    [SerializeField] private (Button, Text)[] _uiSlots = new (Button, Text)[4];
    private readonly List<GameObject> _inCombat = new();
    private CombatBridge BridgeInstance => CombatBridge.Instance;
    private int _nextInOrder;

    private void Start()
    {
        SpawnCombatants();
        Refresh();
        NextTurn();
    }

    // Combat handlers
    private void NextTurn()
    {
        if (_inCombat.Count == 0) return;

        _nextInOrder %= _inCombat.Count;

        GameObject combatantObject = _inCombat[_nextInOrder];
        if (!combatantObject.TryGetComponent(out Turn turn))
        {
            Debug.LogError($"{combatantObject.name} has no turn component.", combatantObject);
            return;
        }

        // Either turn handler returns both chosen action and target selection, which is passed to Cast for completion
        (Action, Combatant) turnAction = turn.Act();
        Cast(turnAction.Item1, turnAction.Item2);

        _nextInOrder++;
    }
    private void Refresh()
    {
        _inCombat.OrderBy(o => o.GetComponent<Combatant>()._initiative);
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
                    _inCombat.Add(Instantiate(original: o, position: _playerSpawnPoints[playerPos].transform.position, rotation: _playerSpawnPoints[playerPos].transform.rotation));
                    playerPos++;
                    break;
                case Faction.enemy:
                    _inCombat.Add(Instantiate(original: o, position: _enemySpawnPoints[enemyPos].transform.position, rotation: _enemySpawnPoints[enemyPos].transform.rotation));
                    enemyPos++;
                    break;
                default:
                    Debug.LogError("Unknown faction has been attempted to spawn");
                    break;
            }
        }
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
        if (target._currentHealth <= amount)
        {
            target._currentHealth = 0;
            target._dead = true;
        }
        else target._currentHealth -= amount;
    }
    public void Heal(Combatant target, int amount)
    {
        if (target._currentHealth + amount < target._maxHealth)
        {
            target._currentHealth = target._maxHealth;
        }
        else target._currentHealth += amount;
    }

    // UI
    private void ActionsToUI(List<Action> actions)
    {
        if (actions.Count > 4) Debug.LogError("Illegal number of actions");

        int i = 0;
        foreach(Action action in actions)
        {
            _uiSlots[i].Item2.text = action._name;
        }
    }
}
