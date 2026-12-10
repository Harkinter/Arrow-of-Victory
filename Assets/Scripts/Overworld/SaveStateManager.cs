using System.Collections.Generic;
using UnityEngine;

public class SaveStateManager : MonoBehaviour
{

    [Header("Prefabs")]
    [SerializeField] GameObject playerPrefab;
    [SerializeField] private Vector3 playerPosition = Vector3.zero;
    private Dictionary<Vector3, bool> spawners = new();


    public static SaveStateManager Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);

        RestoreWorld();
    }
    public void RestoreWorld()
    {
        Instantiate(playerPrefab, playerPosition, playerPrefab.transform.rotation);

        GameObject[] spawns = GameObject.FindGameObjectsWithTag("Spawn");
        foreach (GameObject o in spawns)
        {
            spawners.TryAdd(o.transform.position, true);
            if (spawners[o.transform.position]) o.GetComponent<Spawner>().Spawn();
        }
    }

    public void PackWorld()
    {
        playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position;
    }

    public void DisableSpawner(Vector3 position)
    {
        if (spawners.ContainsKey(position)) spawners[position] = false;
    }
}
