using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CombatManager : MonoBehaviour
{
    private CombatBridge BridgeInstance => CombatBridge.Instance;
    [SerializeField] private List<Transform> _playerSpawnPoints = new(4);
    [SerializeField] private List<Transform> _enemySpawnPoints = new(4);
    private readonly List<GameObject> _inCombat = new();
    private int _nextInOrder;

    private void Start()
    {
        SpawnCombatants();
        Refresh();
    }

    private void NextTurn()
    {
        if (_inCombat.Count == 0) return;

        _nextInOrder %= _inCombat.Count;

        GameObject combatantObject = _inCombat[_nextInOrder];
        if (!combatantObject.TryGetComponent(out TurnInterface turn))
        {
            Debug.LogError($"{combatantObject.name} has no turn component.", combatantObject);
            return;
        }

        turn.Act();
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
        BridgeInstance.EndCombat();
    }
}
