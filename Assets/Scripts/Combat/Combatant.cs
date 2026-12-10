
using System.Collections.Generic;
using UnityEngine;
public class Combatant : MonoBehaviour
{
    [Header("Properties")]
    public string _characterName = "";
    public Faction _faction;
    public ControlType _controlType;
    public int _maxHealth;
    public int _defense;
    public int _initiative;
    public List<Action> _actions;

    [HideInInspector] public int _currentHealth;
    [HideInInspector] public bool _dead;
}

public enum Faction
{
    player,
    enemy
}

public enum ControlType
{
    player,
    artificial
}
