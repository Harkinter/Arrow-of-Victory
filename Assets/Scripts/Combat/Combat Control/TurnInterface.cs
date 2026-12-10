using UnityEngine;

public abstract class TurnInterface : MonoBehaviour
{
    /// <summary>
    /// Turn action interface for either AI or Player controlled behaviour
    /// </summary>
    public abstract void Act();
}
