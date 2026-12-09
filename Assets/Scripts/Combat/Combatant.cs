
using System.Collections.Generic;
using UnityEngine;
public class Combatant : MonoBehaviour
{
    [Header("Properties")]
    public Faction _faction;
    public int _maxHealth;
    public int _defense;
    public int _initiative;
    public List<Action> _actions;
    public TurnInterface _turn;

    [HideInInspector] public int _currentHealth;
    [HideInInspector] public bool _dead;
}

public enum Faction
{
    player,
    enemy
}
