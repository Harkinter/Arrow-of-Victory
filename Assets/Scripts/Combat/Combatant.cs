
using System.Collections.Generic;
using TMPro;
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

    [Header("UI")]
    public TMP_Text healthVisual;

    [HideInInspector] public int _currentHealth;

    private void Start()
    {
        _currentHealth = _maxHealth;
        healthVisual.text = $"{_currentHealth}/{_maxHealth}";
    }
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
