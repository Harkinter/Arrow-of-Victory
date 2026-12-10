using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public Move _move;
    public Transform _player;
    public float _detectionRange = 5f;

    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void FixedUpdate()
    {
        if (Vector3.Distance(_player.position, transform.position) <= _detectionRange)
        {
            _move.Movement((_player.position - transform.position).normalized);
        }
        else
        {
            _move.Movement(Vector3.zero);
        }
    }
}