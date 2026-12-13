using Unity.Cinemachine;
using UnityEngine;

public class SetVisionToPlayer : MonoBehaviour
{
    [SerializeField] private CinemachineCamera cineCamera;
    public void Attach()
    {
        cineCamera.Follow = GameObject.FindGameObjectWithTag("Player").transform;
    }
}