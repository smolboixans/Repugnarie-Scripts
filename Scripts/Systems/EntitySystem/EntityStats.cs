using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public abstract class EntityStats : Character
{
    [Header("Character Stats")]
    [SerializeField] protected List<Skill> _skills = new List<Skill>();
    [SerializeField] protected List<PowerUp> _buffs = new List<PowerUp>();
    
    public CharacterStats _charStats;

    protected override void Start()
    {
        base.Start();
        _charStats = _defaultStats.Clone();
        UpdateStats();
        curHealth = _charStats._maxHealth;
    }
    public virtual void AddBuff(PowerUp p) { _buffs.Add(p); }
    public virtual void AddSkill(Skill s) { _skills.Add(s); }

    public virtual void UpdateStats()
    {
        CharacterStats tempStats = _charStats.Clone();
        foreach (PowerUp pup in _buffs)
        {
            switch (pup._statBonus)
            {
                case CharStats.MaxHealth:
                    tempStats._maxHealth += pup._bonusVal;
                    break;
                case CharStats.ClassDie:
                    tempStats._classDie += pup._bonusVal;
                    break;
                case CharStats.Speed:
                    tempStats._speed += pup._bonusVal;
                    break;
                case CharStats.Attack:
                    tempStats._attack += pup._bonusVal;
                    break;
                case CharStats.Damage:
                    tempStats._damage += pup._bonusVal;
                    break;
                case CharStats.Armor:
                    tempStats._armor += pup._bonusVal;
                    break;
            }
        }
        _charStats = tempStats;
    }
}
