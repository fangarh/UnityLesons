using UnityEngine;
using System.Collections;

namespace Assets._Project.Code
{
	public class CommandController: MonoBehaviour
	{

        [Header("Refs")]
        [SerializeField] private SelectionController selection;
        [SerializeField] private Camera cam;

        [Header("Raycast")]
        [SerializeField] private LayerMask groundMask;

        [Header("Formation")]
        [SerializeField] private float spacing = 1.5f; // расстояние между юнитами в строю
        [SerializeField] private int maxColumns = 10;  // ширина сетки формации

        private void Awake()
        {
            if (selection == null) selection = GetComponent<SelectionController>();
            if (cam == null) cam = Camera.main;
        }

        private void Update()
        {
            // ПКМ — Move
            if (Input.GetMouseButtonDown(1))
            {
                if (selection == null || selection.Selected.Count == 0) return;
                if (cam == null) return;

                if (TryGetGroundPoint(out Vector3 point))
                {
                    bool attackMove = Input.GetKey(KeyCode.Z);
                    IssueMoveFormation(point, attackMove);
                }
            }
        }

        private bool TryGetGroundPoint(out Vector3 point)
        {
            point = default;

            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 2000f, groundMask))
            {
                point = hit.point;
                return true;
            }

            return false;
        }

        private void IssueMoveFormation(Vector3 center, bool attackMove)
        {
            var units = selection.Selected;
            int count = units.Count;

            int cols = Mathf.Min(maxColumns, Mathf.CeilToInt(Mathf.Sqrt(count)));
            int rows = Mathf.CeilToInt(count / (float)cols);

            float width = (cols - 1) * spacing;
            float height = (rows - 1) * spacing;

            Vector3 forward = cam.transform.forward;
            forward.y = 0f;
            forward.Normalize();

            Vector3 right = cam.transform.right;
            right.y = 0f;
            right.Normalize();

            Vector3 origin = center - right * (width * 0.5f) - forward * (height * 0.5f);

            for (int i = 0; i < count; i++)
            {
                int r = i / cols;
                int c = i % cols;

                Vector3 slot = origin + right * (c * spacing) + forward * (r * spacing);
                slot.y = units[i].transform.position.y;

                // Вместо прямого mover.SetMoveTarget — отдаём приказ мозгу
                UnitBrain brain = units[i].GetComponent<UnitBrain>();
                if (brain != null)
                {
                    brain.IssueOrder(slot, attackMove ? UnitBrain.OrderMode.AttackMove : UnitBrain.OrderMode.Move);
                }
                else
                {
                    // fallback
                    UnitMover mover = units[i].GetComponent<UnitMover>();
                    if (mover != null) mover.SetMoveTarget(slot);
                }
            }
        }
    }
}