using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Properties")]
    [SerializeField] private float visionDistance;

    [Header("Requirements")]
    [SerializeField] private Move _move;
    
    private Transform _player;
    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void FixedUpdate()
    {
        Vector3 relativePosition = _player.transform.position - transform.position;
        float distance = Mathf.Abs(relativePosition.x) + Mathf.Abs(relativePosition.z);
        Debug.Log(distance); // REMOVE
        if (distance <= visionDistance) _move.Movement((_player.position - transform.position).normalized);
    }

}