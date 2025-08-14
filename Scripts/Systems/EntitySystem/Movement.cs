using System.Collections;
using UnityEngine;

public abstract class Movement : EntityStats
{
    [Header("Movement")]
    [SerializeField] private Vector2 spriteOffset = new Vector3(0.5f, 0.5f);
    public bool isPassable = false;
    [SerializeField] protected float movingSpeed = 0.4f;
    [SerializeField] protected float movingMult = 3f;
    protected Grid worldGrid;
    protected Vector4 movementBounds;
    public AffectedBoard _movementBoard;
    protected bool isMoving = false;
    protected IEnumerator moveCoroutine;

    protected override void Start()
    {
        base.Start();
        worldGrid = GridManager.instance._worldGrid;
        SetPosition(_defPosition);
        movementBounds = _movementBoard switch
        {
            AffectedBoard.Player => GridManager.instance._playerBounds,
            AffectedBoard.Enemy => GridManager.instance._bossBounds,
            _ => GridManager.instance._worldBounds,
        };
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
    protected bool WithinBoundaries(Vector2Int cell, Vector4 bounds)
    {
        if (cell.x <= bounds.w && cell.x >= bounds.x)
            if (cell.y >= bounds.z && cell.y <= bounds.y)
                return true;

        return false;
    }
    private float elapsedTime = 0;
    protected IEnumerator GraduallyMove(float moveTime)
    {
        isMoving = true;
        elapsedTime = moveTime;
        while (elapsedTime > 0)
        {
            elapsedTime -= Time.deltaTime * movingMult;
            float percent = (moveTime - elapsedTime) / moveTime;
            transform.localPosition = Vector2.Lerp(transform.localPosition, curPosition + spriteOffset, percent);
            yield return null;
        }
        isMoving = false;
    }

    public override void SetPosition(Vector2Int pos)
    {
        base.SetPosition(pos);
        transform.localPosition = curPosition + spriteOffset;
    }
}
