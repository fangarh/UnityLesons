using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Code
{
	public class SquadController: MonoBehaviour
	{
        private Squad activeSquad = new();

        public bool HasSquad => activeSquad != null && !activeSquad.IsEmpty;

        public void SetFromSelection(IReadOnlyList<UnitView> selected)
        {
            activeSquad = new Squad();

            List<UnitBrain> brains = new();
            for (int i = 0; i < selected.Count; i++)
            {
                if (selected[i] == null) continue;

                UnitBrain brain = selected[i].GetComponent<UnitBrain>();
                if (brain != null)
                    brains.Add(brain);
            }

            activeSquad.SetUnits(brains);
        }

        public void IssueOrder(Vector3 point, UnitBrain.OrderMode mode)
        {
            if (activeSquad == null || activeSquad.IsEmpty) return;

            activeSquad.RemoveDead();
            activeSquad.IssueOrder(point, mode);
        }
    }
}