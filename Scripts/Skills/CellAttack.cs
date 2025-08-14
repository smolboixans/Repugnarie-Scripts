using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New CellsAttack", menuName = "Actions/My Custom CellsAttack")]
public class CellAttack : Skill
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
        while (tempCells.Count < _size)
        {
            int newX = (int)UnityEngine.Random.Range(bounds.x, bounds.w + 1);
            int newY = (int)UnityEngine.Random.Range(bounds.z, bounds.y + 1);
            Vector2Int randCell = new Vector2Int(newX, newY);
            if (!tempCells.Contains(randCell) && randCell != casterPos && WithinBoundaries(randCell,bounds))
                tempCells.Add(randCell);
        }
        //purge already-existing cells
        //purge out-of-bounds cells
        return tempCells;
    }
}