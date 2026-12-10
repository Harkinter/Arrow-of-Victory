using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject entity;
    [SerializeField] List<GameObject> team;

    public void Spawn()
    {
        if (team.Count != 0 && entity != null)
        {
            var o = Instantiate(entity, transform.position, transform.rotation).GetComponent<Enemy>();
            o.enemyTeam = team;
            o.spawner = gameObject;
        }
    }
}
