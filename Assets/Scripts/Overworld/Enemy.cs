using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public List<GameObject> enemyTeam;
    public GameObject spawner;
    private bool triggered;
    private void OnCollisionEnter(Collision collision)
    {
        if (triggered) return;
        triggered = true;

        if (!collision.gameObject.CompareTag("Player")) return;

        List<GameObject> combatants = enemyTeam;
        SaveStateManager.Instance.DisableSpawner(spawner.transform.position);
        CombatBridge.Instance.StartCombat(combatants);
    }
}
