
using System.Collections.Generic;
using UnityEngine;
public class Combatant : MonoBehaviour
{
    public int _maxHealth;
    public int _currentHealth;
    public int _defense;
    public int _initiative;
    public List<Action> _actions;
    public Faction _faction;
    public TurnInterface _turn;

    private void Start()
    {
        _currentHealth = _maxHealth;
    }
}

public enum Faction
{
    player,
    enemy
}
