using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New ColAttack", menuName = "Actions/My Custom ColAttack")]
public class ColumnAttack : Skill
{
    public override bool Resolve(List<Vector2Int> aCells)
    {
        return base.Resolve(aCells);
    }

    public override List<Vector2Int> GetAffectedCells(Vector2Int casterPos)
    {
        //get random cells within bounds
        //purge already-existing cells
        //purge out-of-bounds cells
        return base.GetAffectedCells(casterPos);
    }
}