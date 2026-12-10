using UnityEngine;

public abstract class Turn : MonoBehaviour
{
    public abstract (Action, Combatant) Act();
}
