using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public abstract class ActionAgent : Movement
{
    [Header("Actions")]
    [SerializeField] protected int maxSkills = 0;
    [SerializeField] protected Skill defaultSkill;
    protected List<Skill> _charSkills = new List<Skill>();
    [HideInInspector] public int _skillsCount = 0;

    protected Skill readiedSkill;
    protected List<Vector2Int> readiedCells = new List<Vector2Int>();

    protected override void Start()
    {
        base.Start();
        if (defaultSkill != null && _charSkills.Count <= 0) AddSkill(defaultSkill);
    }

    protected override void Update()
    {
        base.Update();
        if (_skillsCount != _charSkills.Count) _skillsCount = _charSkills.Count;
        if (curHealth > _charStats._maxHealth) curHealth = _charStats._maxHealth;
    }

    public virtual bool ResolveSkill()
    {
        if (readiedSkill != null)
        {
            bool hasHit = readiedSkill.Resolve(readiedCells);
            readiedSkill = null;
            readiedCells.Clear();
            return hasHit;
        }
        return false;
    }
    
    protected virtual void PrepareSkill(Skill s)
    {
        readiedSkill = s;
        readiedCells = readiedSkill.GetAffectedCells(curPosition);
    }

    protected Skill GetRandomSkill()
    {
        int ind = UnityEngine.Random.Range(0, _skillsCount);
        return _charSkills[ind];
    }

    public override void AddBuff(PowerUp p)
    {
        base.AddBuff(p);
        UpdateStats();
    }

    public override void UpdateStats()
    {
        base.UpdateStats();
        _charSkills = UpdateSkills();
    }

    public override void AddSkill(Skill s)
    {
        if (maxSkills > 0 && _skillsCount < maxSkills)
        {
            base.AddSkill(s);
            _charSkills = UpdateSkills();
        }
    }

    public virtual List<Skill> BuffSkills()
    {
        List<Skill> temp = new List<Skill>();
        foreach (Skill s in _skills)
        {
            temp.Add(s.Clone());
        }
        foreach (Skill s in temp)
        {
            foreach (PowerUp pup in _buffs)
            {
                if (pup._affectedSkill != null && _skills.Contains(pup._affectedSkill))
                {
                    switch (pup._skillBonus)
                    {
                        case SkillStats.Attack:
                            s._attack += pup._skillBonusVal;
                            break;
                        case SkillStats.Damage:
                            s._damage += pup._skillBonusVal;
                            break;
                        case SkillStats.Duration:
                            s._duration += pup._skillBonusVal;
                            break;
                        case SkillStats.Range:
                            s._range += pup._skillBonusVal;
                            break;
                        case SkillStats.Size:
                            s._size += pup._skillBonusVal;
                            break;
                    }
                }
            }
        }
        return temp;
    }

    public virtual List<Skill> UpdateSkills()
    {
        List<Skill> temp = BuffSkills();
        foreach (Skill s in temp)
        {
            s._attack += _charStats._attack;
            s._damage += _charStats._damage;
        }
        return temp;
    }
}