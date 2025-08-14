using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New RowAttack", menuName = "Actions/My Custom RowAttack")]
public class RowAttack : Skill
{
    public override bool Resolve(List<Vector2Int> aCells)
    {
        return base.Resolve(aCells);
    }

    public override List<Vector2Int> GetAffectedCells(Vector2Int casterPos)
    {
        Vector4 bounds = GetAffectedBounds();
        List<Vector2Int> tempCells = new List<Vector2Int>();
        //get random cells within bounds
        for (int i = 0; i < _size; i++)
        {
            int y = (int)(Mathf.Round(i / 2) * Mathf.Pow(-1, i));
            for (int x = (int)bounds.x; x <= bounds.w; x++)
            {
                Vector2Int rowCell = new Vector2Int(x, casterPos.y + y);
                if (!tempCells.Contains(rowCell) && rowCell != casterPos && WithinBoundaries(rowCell, bounds))
                    tempCells.Add(rowCell);

            }
        }
        //purge already-existing cells
        //purge out-of-bounds cells
        return tempCells;
    }
}