using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class EnemyCharacter : ActionAgent
{
    //has phases when they die
    //only destroy when no phases left; else revive w/ new phase
    //move randomly 
    //prepare skills and set own turn duration
    [Header("Enemy Stats")]

    [SerializeField] protected bool isBoss = false;
    public int _curPhase = 0;
    [SerializeField] protected List<Phase> _phases = new List<Phase>();

    [SerializeField] protected int maxQueue = 5;
    [SerializeField] protected List<Skill> queuedActions = new List<Skill>();

    private int turns = 0;

    protected override void Start()
    {
        base.Start();
        gameObject.name = _charStats.name;
        if (isBoss) {
            if (EnemyManager.instance._curBoss != null && EnemyManager.instance._curBoss != this) Destroy(this.gameObject);
            if (EnemyManager.instance._curBoss == null) EnemyManager.instance._curBoss = this;
        }
        if (!GridManager.instance._gameCharacters.Contains(this)) GridManager.instance._gameCharacters.Add(this);
        if (_charStats._mainSprite != null) GetComponentInChildren<SpriteRenderer>().sprite = _charStats._mainSprite;
    }

    public override void Die()
    {
        if (_phases.Count <= 0 || _curPhase > _phases.Count-1) {
            base.Die();
            if (isBoss) EnemyManager.instance._curBoss = null;
            if (GridManager.instance._gameCharacters.Contains(this)) GridManager.instance._gameCharacters.Remove(this);
            Destroy(this.gameObject);
        }
        else
            Revive();
    }

    protected override void Update()
    {
        base.Update();
        if (queuedActions.Count < maxQueue) queuedActions.Add(GetRandomSkill());
    }

    void ResolvePhase()
    {
        _charStats = _phases[_curPhase]._stats;
        gameObject.name = _charStats.name;
        _skills.Clear();
        foreach (Skill s in _phases[_curPhase]._skills)
        {
            _skills.Add(s.Clone());
        }

        turns = 0;
        readiedSkill = null;
        readiedCells.Clear();
        queuedActions.Clear();
        GridManager.instance._overlayTiles.ClearAllTiles();

        _curPhase++;
    }

    public override void Revive()
    {
        ResolvePhase();
        UpdateStats();
        base.Revive();
        if (_charStats._mainSprite != null) GetComponentInChildren<SpriteRenderer>().sprite = _charStats._mainSprite;
        curHealth = _charStats._maxHealth;
    }

    public override void ResolveCharacter()
    {
        base.ResolveCharacter();
        if (readiedSkill != null)
        {
            if (turns > 0)
                turns--;
            else
            {
                ResolveSkill();
                queuedActions.RemoveAt(0);
            }
        }
        else
        {
            int die = (int)UnityEngine.Random.Range(0, 11);
            if (die < 7)
                Move();
            else
                PrepareSkill(GetRandomSkill()); 
        }
    }

    void Move()
    {
        Vector2Int move = new Vector2Int(Random.Range(-1,2), Random.Range(-1,2));
        if (WithinBoundaries(curPosition + move, movementBounds) && !CheckForConflict(curPosition + move))
        {
            curPosition += move;
            moveCoroutine = GraduallyMove(movingSpeed);
            StartCoroutine(moveCoroutine);
        }
        else
            PrepareSkill(GetRandomSkill()); 
    }

    protected override void PrepareSkill(Skill s)
    {
        base.PrepareSkill(s);
        turns = readiedSkill._duration;
        foreach (Vector2Int cell in readiedCells)
            GridManager.instance._overlayTiles.SetTile(new Vector3Int(cell.x, cell.y, 0), GridManager.instance._warningOverlayTile);

    }
    public override bool ResolveSkill()
    {
        bool hasHit = base.ResolveSkill();
        GridManager.instance._overlayTiles.ClearAllTiles();
        return hasHit;
    }
}  