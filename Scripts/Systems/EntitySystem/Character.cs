using UnityEngine;

public abstract class Character : MonoBehaviour
{
    [Header("General")]
    public Vector2Int _defPosition;
    protected Vector2Int curPosition;
    public CharacterStats _defaultStats;
    public CharacterState _charState = CharacterState.Idle;
    protected MoveType prevMove = MoveType.Idle;
    protected int curHealth;

    protected virtual void Start()
    {
        if (_defaultStats == null) Destroy(this.gameObject);
        curHealth = _defaultStats._maxHealth;
    }

    protected virtual void Update()
    {
        if (curHealth <= 0 && _charState != CharacterState.Dead)
        {
            Die();
            return;
        }
    }

    public virtual void ResolveCharacter() {  }

    public Vector2Int GetPosition() { return curPosition; }
    public int GetHealth() { return curHealth; }
    public virtual void SetPosition(Vector2Int pos) { _defPosition = pos; curPosition = pos;}
    public virtual void Die() { _charState = CharacterState.Dead; Debug.Log(name + " has died!"); }
    public virtual void Revive() { _charState = CharacterState.Idle; }
    public virtual void Hurt(int damage) { curHealth -= damage; }
}
