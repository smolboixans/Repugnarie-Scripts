using System.Collections.Generic;
using UnityEngine;

// determine what kind of attack it is
// its values (damage, range, radius, duration, state condition)
//what part of the board will it affect (caster, enemy, all)

public abstract class Skill : ScriptableObject
{
    public Sprite _icon;
    public string _description;
    [Space]
    public int _attack; // if the attack has any extra bonuses; negative attack will always hit self
    public int _damage; // how much the attack damage will be; negative damage will instead roll self's class die
    public int _range; // how far from the caster will this spell affect
    public int _size; // how big/wide the spell will be from its range
    public int _duration; // how long until the skill is resolved; inapplicable on player casts
    [Space]
    public AffectedBoard _affectedBoard; // on what board will these skills affect
    public GameObject _effect;

    protected bool WithinBoundaries(Vector2Int cell, Vector4 bounds)
    {
        if (cell.x <= bounds.w && cell.x >= bounds.x)
            if (cell.y >= bounds.z && cell.y <= bounds.y)
                return true;

        return false;
    }
    protected bool CheckForConflict(Vector2Int cellPos)
    {
        foreach (ActionAgent c in GridManager.instance._gameCharacters)
        {
            if (c.GetPosition() == cellPos && !c.isPassable)
                return true;
        }
        return false;
    }
    protected int Attack(int ac)
    {
        if (ac == -1) return 1; //indicate if it's a heal
        int atkRoll = UnityEngine.Random.Range(0, 21);
        return atkRoll < ac ? 0 : (atkRoll >= 20 ? 2 : 1);
    }

    protected int Attack(int ac, int bonus)
    {
        if (ac == -1) return 1; //indicate if it's a heal
        int atkRoll = UnityEngine.Random.Range(0, 21);
        return atkRoll + bonus < ac ? 0 : (atkRoll >= 20 ? 2 : 1);
    }

    protected Vector4 GetAffectedBounds()
    {
        switch (_affectedBoard)
        {
            case AffectedBoard.Player:
                return GridManager.instance._playerBounds;
            case AffectedBoard.Enemy:
                return GridManager.instance._bossBounds;
            case AffectedBoard.All:
            default:
                return GridManager.instance._worldBounds;
        }
    }
    public virtual bool Resolve(List<Vector2Int> aCells)
    {
        bool hasHit = false;
        foreach (Vector2Int cell in aCells)
        {
            foreach (ActionAgent agent in GridManager.instance._gameCharacters)
            {
                if (agent.GetPosition() == cell)
                {
                    int dam = Attack(agent._charStats._armor, _attack);
                    if (dam == 2 && GridManager.instance._critParticle != null) Instantiate(GridManager.instance._critParticle, new Vector3(cell.x, cell.y, 0), Quaternion.identity);
                    else if (dam == 0 && GridManager.instance._missParticle != null) Instantiate(GridManager.instance._missParticle, new Vector3(cell.x, cell.y, 0), Quaternion.identity);
                    agent.Hurt(dam * _damage);
                    Debug.Log("Damage: " + dam * _damage);
                    hasHit = true;
                }
            }
            if (_effect != null) Instantiate(_effect, new Vector3(cell.x, cell.y, 0), Quaternion.identity);
        }
        return hasHit;
    }

    public Skill Clone()
    {
        return Instantiate(this);
    }

    public virtual List<Vector2Int> GetAffectedCells(Vector2Int casterPos) { return new List<Vector2Int>(); }
    
}
