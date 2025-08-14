using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New SupportAction", menuName = "Actions/My Custom SupportAction")]
public class SupportAction : Skill
{
    public override bool Resolve(List<Vector2Int> aCells)
    {
        return base.Resolve(aCells);
    }

    public override List<Vector2Int> GetAffectedCells(Vector2Int casterPos)
    {
        return new List<Vector2Int>{casterPos};
    }
}