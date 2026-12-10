using UnityEngine;

public class TimedDisable : MonoBehaviour
{
    [SerializeField] private float untilDisable;
    private void OnEnable()
    {
        Invoke(nameof(DisableThis), untilDisable);
    }
    private void DisableThis()
    {
        gameObject.SetActive(false);
    }
}
