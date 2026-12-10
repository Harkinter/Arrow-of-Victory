using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private List<GameObject> enemyTeam;
    private bool triggered;
    private void OnCollisionEnter(Collision collision)
    {
        if (triggered) return;
        triggered = true;
        // if (!collision.gameObject.TryGetComponent(out PlayerTeam playerTeam))
        List<GameObject> combatants = enemyTeam;
        // combatants.AddRange(combatants);
        CombatBridge.Instance.StartCombat(combatants);
    }
}
