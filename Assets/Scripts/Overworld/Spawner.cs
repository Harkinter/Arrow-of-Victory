using System;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject enemy;
    [SerializeField] private List<GameObject> enemyTeam;
    public void Spawn(GameObject player)
    {
        GameObject e = Instantiate(enemy, gameObject.transform.position, enemy.transform.rotation);
        e.GetComponent<Enemy>().enemyTeam = enemyTeam;
        e.GetComponent<EnemyController>()._player = player.transform;
    }
}
