using UnityEngine;

[RequireComponent(typeof(Move))]
public class Controls : MonoBehaviour
{
    // Required components
    private Move move;

    // Private values
    private OverworldControl input; // The entire input system

    private void OnDestroy()
    {
        input.Disable();
    }
    private void Awake()
    {
        input = new();
        input.Enable();
        move = GetComponent<Move>();
    }
    private void Update()
    {
        Vector2 dir = input.Player.Move.ReadValue<Vector2>().normalized;
        move.Movement(new Vector3(dir.x, 0, dir.y));
    }
}
