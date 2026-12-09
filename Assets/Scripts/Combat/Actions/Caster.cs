using UnityEngine;

public static class Caster
{
    public static void Cast(Action action, Combatant target)
    {
        switch (action._actionType)
        {
            case ActionType.attack:
                Attack(target, action._power);
                break;
            case ActionType.heal:
                Heal(target, action._power);
                break;
        }
    }
    public static void Attack(Combatant target, int amount)
    {
        if (target._currentHealth <= amount)
        {
            target._currentHealth = 0;
            target._dead = true;
        }
        else target._currentHealth -= amount;
    }
    public static void Heal(Combatant target, int amount)
    {
        if (target._currentHealth + amount < target._maxHealth)
        {
            target._currentHealth = target._maxHealth;
        }
        else target._currentHealth += amount;
    }
}
