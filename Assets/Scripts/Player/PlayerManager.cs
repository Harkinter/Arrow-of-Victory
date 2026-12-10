using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public void BeginCombat()
    {
        if (CombatBridge.Instance == null)
        {
            Debug.LogError("Cannot begin combat because no CombatBridge is present.", this);
            return;
        }

        CombatBridge.Instance.StartCombat();
    }
}
