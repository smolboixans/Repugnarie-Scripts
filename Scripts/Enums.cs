public enum CharacterState
{
    Moved,
    Idle,
    Hurt,
    Stuck,
    Dead
}
public enum AffectedBoard
{
    Player,
    Enemy,
    All
}

public enum SkillStats
{
    Attack,
    Damage,
    Range,
    Size,
    Duration,
    AttackType
}

public enum CharStats
{
    MaxHealth,
    ClassDie,
    Speed,
    Attack,
    Damage,
    Armor
}

public enum GameState
{
    Idle,
    InGame,
    Paused,
    GameOver,
    Victory
}

public enum MoveType
{
    Idle,
    Move,
    Attacked
}