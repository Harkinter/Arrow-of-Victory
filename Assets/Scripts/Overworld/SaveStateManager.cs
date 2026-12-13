using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class SaveStateManager : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] GameObject playerPrefab;
    [SerializeField] private Vector3 playerPosition;

    private Vector3 savedPosition;
    private readonly Dictionary<Vector3, bool> spawners = new();
    public static SaveStateManager Instance;
    private void Start()
    {
        savedPosition = playerPosition;
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        RestoreWorld();
    }
    public void RestoreWorld()
    {
        GameObject player = Instantiate(playerPrefab, savedPosition, playerPrefab.transform.rotation);
        GameObject[] spawns = GameObject.FindGameObjectsWithTag("Spawn");
        foreach (GameObject o in spawns)
        {
            spawners.TryAdd(o.transform.position, true);
            if (spawners[o.transform.position]) o.GetComponent<Spawner>().Spawn(player);
        }
        GameObject.FindGameObjectWithTag("Camera").GetComponent<SetVisionToPlayer>().Attach();
    }

    public void DestroyWorld()
    {
        savedPosition = playerPosition;
        spawners.Clear();
        RestoreWorld();
    }

    public void PackWorld()
    {
        savedPosition = GameObject.FindGameObjectWithTag("Player").transform.position;
    }

    public void DisableSpawner(Vector3 position)
    {
        if (spawners.ContainsKey(position)) spawners[position] = false;
    }
}
