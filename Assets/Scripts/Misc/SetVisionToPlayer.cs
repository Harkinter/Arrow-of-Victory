using Unity.Cinemachine;
using UnityEngine;

public class SetVisionToPlayer : MonoBehaviour
{
    [SerializeField] private CinemachineCamera cineCamera;

    private void Start()
    {
        cineCamera.Follow = GameObject.FindGameObjectWithTag("Player").transform;
    }
}