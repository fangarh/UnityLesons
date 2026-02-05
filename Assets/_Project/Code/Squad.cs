using Assets._Project.Code;
using System.Collections.Generic;
using UnityEngine;

public class Squad
{
    public readonly List<UnitBrain> units = new();

    public UnitBrain.OrderMode currentOrder = UnitBrain.OrderMode.Move;
    public Vector3 targetPoint;

    public bool IsEmpty => units.Count == 0;

    public void SetUnits(IEnumerable<UnitBrain> newUnits)
    {
        units.Clear();
        units.AddRange(newUnits);
    }

    public void IssueOrder(Vector3 point, UnitBrain.OrderMode order)
    {
        targetPoint = point;
        currentOrder = order;

        for (int i = 0; i < units.Count; i++)
        {
            if (units[i] != null)
                units[i].IssueOrder(point, order);
        }
    }

    public void RemoveDead()
    {
        units.RemoveAll(u => u == null);
    }
}
