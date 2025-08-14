using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New SummonAction", menuName = "Actions/My Custom SummonAction")]
public class SummonAction : Skill
{
    public GameObject _summons;
    public override bool Resolve(List<Vector2Int> aCells)
    {
        foreach (Vector2Int cell in aCells)
        {
            EnemyCharacter em = Instantiate(_summons, new Vector3(cell.x, cell.y, 0), Quaternion.identity, GridManager.instance._worldGrid.transform).GetComponent<EnemyCharacter>();
            em.SetPosition(cell);
        }

        return true;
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
            if (!tempCells.Contains(randCell) && randCell != casterPos && WithinBoundaries(randCell, bounds) && !CheckForConflict(randCell))
                tempCells.Add(randCell);
        }
        //purge already-existing cells
        //purge out-of-bounds cells
        return tempCells;
    }
}