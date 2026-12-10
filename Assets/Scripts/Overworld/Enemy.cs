using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private List<GameObject> enemyTeam;
    private void OnCollisionEnter(Collision collision)
    {
        // if (!collision.gameObject.TryGetComponent(out PlayerTeam playerTeam))
        List<GameObject> combatants = enemyTeam;
        // combatants.AddRange(combatants);
        CombatBridge.Instance.StartCombat(combatants);
    }
}
