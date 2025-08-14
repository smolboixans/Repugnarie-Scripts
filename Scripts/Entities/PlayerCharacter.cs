using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacter : ActionAgent
{
    public static PlayerCharacter instance;
    void Awake()
    {
        if (instance != null && instance != this) Destroy(this.gameObject);
        if (instance == null) instance = this;
    }

    protected Animator anim;
    private float idleTimer;
    [SerializeField] private float maxIdleTime;

    private int deaths = 0;

    protected override void Start()
    {
        base.Start();
        anim = GetComponentInChildren<Animator>();
        if (!GridManager.instance._gameCharacters.Contains(this)) GridManager.instance._gameCharacters.Add(this);
        Debug.Log("Player Character has been initialized!");
    }

    protected override void Update()
    {
        base.Update();
        if (_charState == CharacterState.Dead)
            anim.SetBool("Dead", true);
        else
        {
            anim.SetBool("Dead", false);
            if (idleTimer > 0)
            {
                anim.SetBool("Idle", false);
                idleTimer -= Time.deltaTime;
            }
            else
            {
                _charState = CharacterState.Idle;
                anim.SetBool("Idle", true);
            }
        }

        if (_charState != CharacterState.Dead)
        {
            //movement input
            if (Input.GetButton("Horizontal") && !isMoving)
                Move(new Vector2Int(Mathf.FloorToInt(Input.GetAxisRaw("Horizontal")), 0));
            if (Input.GetButton("Vertical") && !isMoving)
                Move(new Vector2Int(0, Mathf.FloorToInt(Input.GetAxisRaw("Vertical"))));

            //preparing action input
            if (Input.GetButtonDown("MainButton")) PrepareSkill(_charSkills[0]);
            if (Input.GetButtonDown("Skill1") && _skillsCount > 1) PrepareSkill(_charSkills[1]);
            if (Input.GetButtonDown("Skill2") && _skillsCount > 2) PrepareSkill(_charSkills[2]);
            if (Input.GetButtonDown("Skill3") && _skillsCount > 3) PrepareSkill(_charSkills[3]);

            //resolve turn input
            if (Input.GetButtonDown("EndTurn") && _charState == CharacterState.Idle) TurnManager.instance.ResolveTurn();
        }
    }

    public bool IsMaxSkills() { return _skillsCount < maxSkills; }

    private void AnimateMove()
    {
        if (_charState != CharacterState.Dead)
        {
            idleTimer = (10 - _charStats._speed) / 10;
            anim.SetTrigger("Moved");
            _charState = CharacterState.Moved;
        }
    }
    private void AnimateHurt()
    {
        if (_charState != CharacterState.Dead)
        {
            idleTimer = (10 - _charStats._speed) / 10;
            anim.SetTrigger("Hurt");
            _charState = CharacterState.Hurt;
        }
    }

    public override void Hurt(int damage)
    {
        base.Hurt(damage);
        AnimateHurt();
    }
    protected override void PrepareSkill(Skill s)
    {
        base.PrepareSkill(s);
        foreach (Vector2Int cell in readiedCells)
            GridManager.instance._playerTiles.SetTile(new Vector3Int(cell.x, cell.y, 0), GridManager.instance._warningOverlayTile);

    }

    public override bool ResolveSkill()
    {
        bool hasHit = base.ResolveSkill();
        GridManager.instance._playerTiles.ClearAllTiles();
        return hasHit;
    }

    void Move(Vector2Int move)
    {
        if (WithinBoundaries(curPosition + move, movementBounds) && !CheckForConflict(curPosition + move))
        {
            curPosition += move;
            AnimateMove();
            moveCoroutine = GraduallyMove(movingSpeed);
            StartCoroutine(moveCoroutine);
            TurnManager.instance.ResolveTurn();
        }
    }

    public override void ResolveCharacter()
    {
        //resolve prepped skill, if any
        if (ResolveSkill()) GameManager.instance.AddScore(100);
        base.ResolveCharacter();
    }

    public override void UpdateStats()
    {
        base.UpdateStats();
        _charStats._maxHealth -= deaths;
    }

    public override void Revive()
    {
        curHealth = _charStats._maxHealth;
        _charState = CharacterState.Idle;
    }

    public override void Die()
    {
        base.Die();
        deaths++;
    }

    public List<Skill> GetSkills() { return _charSkills; }
}