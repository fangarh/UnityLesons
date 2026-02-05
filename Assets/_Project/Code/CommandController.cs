using Assets._Project.Code;
using UnityEngine;

public class CommandController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private SelectionController selection;
    [SerializeField] private Camera cam;

    [Header("Raycast")]
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private LayerMask unitMask; // слой Unit

    [Header("Formation")]
    [SerializeField] private float spacing = 1.5f;
    [SerializeField] private int maxColumns = 10;

    [Header("Marker (optional)")]
    [SerializeField] private CommandMarker markerPrefab;

    private void Awake()
    {
        if (selection == null) selection = GetComponent<SelectionController>();
        if (cam == null) cam = Camera.main;
    }

    private void Update()
    {
        if (cam == null || selection == null) return;

        // S = Hold
        if (Input.GetKeyDown(KeyCode.S))
        {
            IssueHoldToSelection();
        }

        // ПКМ = командуем
        if (Input.GetMouseButtonDown(1))
        {
            if (selection.Selected.Count == 0) return;

            bool focusAttack = Input.GetKey(KeyCode.X);
            if (focusAttack && TryGetEnemyUnderMouse(out UnitCombat enemy))
            {
                IssueFocusAttack(enemy);
                return;
            }

            // Иначе — команда на землю
            if (TryGetGroundPoint(out Vector3 point))
            {
                bool ignoreEnemies = Input.GetKey(KeyCode.Z); // Z = Move
                IssueMoveFormation(point, ignoreEnemies);
                SpawnMarker(point);
            }
        }
    }

    private void IssueHoldToSelection()
    {
        var units = selection.Selected;
        for (int i = 0; i < units.Count; i++)
        {
            if (units[i] == null) continue;

            UnitBrain brain = units[i].GetComponent<UnitBrain>();
            if (brain != null)
                brain.IssueHold();
        }
    }

    private void IssueFocusAttack(UnitCombat enemy)
    {
        var units = selection.Selected;
        for (int i = 0; i < units.Count; i++)
        {
            if (units[i] == null) continue;

            UnitBrain brain = units[i].GetComponent<UnitBrain>();
            if (brain != null)
                brain.IssueFocusAttack(enemy);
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

    private bool TryGetEnemyUnderMouse(out UnitCombat enemyCombat)
    {
        enemyCombat = null;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out RaycastHit hit, 2000f, unitMask))
            return false;

        UnitCombat uc = hit.collider.GetComponentInParent<UnitCombat>();
        if (uc == null || !uc.IsAlive) return false;

        // враг ли это?
        Team t = hit.collider.GetComponentInParent<Team>();
        if (t == null) return false;

        // сравним с командой первого выбранного
        var selected0 = selection.Selected[0];
        if (selected0 == null) return false;

        Team myTeam = selected0.GetComponent<Team>();
        if (myTeam == null) return false;

        if (t.teamId == myTeam.teamId)
            return false;

        enemyCombat = uc;
        return true;
    }

    private void IssueMoveFormation(Vector3 center, bool ignoreEnemies)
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

        UnitBrain.OrderMode mode = ignoreEnemies ? UnitBrain.OrderMode.Move : UnitBrain.OrderMode.AttackMove;

        for (int i = 0; i < count; i++)
        {
            if (units[i] == null) continue;

            int r = i / cols;
            int c = i % cols;

            Vector3 slot = origin + right * (c * spacing) + forward * (r * spacing);
            slot.y = units[i].transform.position.y;

            UnitBrain brain = units[i].GetComponent<UnitBrain>();
            if (brain != null)
            {
                brain.IssueOrder(slot, mode);
                continue;
            }

            UnitMover mover = units[i].GetComponent<UnitMover>();
            if (mover != null)
                mover.SetMoveTarget(slot);
        }
    }

    private void SpawnMarker(Vector3 point)
    {
        if (markerPrefab == null) return;

        // чуть приподнимем, чтобы не мерцал в плоскости
        Vector3 p = point;
        p.y += 0.05f;

        Instantiate(markerPrefab, p, Quaternion.identity);
    }
}
