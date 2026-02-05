using Assets._Project.Code;
using System.Collections.Generic;
using UnityEngine;

public class SelectionController : MonoBehaviour
{
    [Header("Raycast")]
    [SerializeField] private Camera cam;
    [SerializeField] private LayerMask unitMask;

    [Header("Debug (Scene view gizmos)")]
    [SerializeField] private bool debugDrawRay = true;
    [SerializeField] private bool selectOnlyPlayerTeam = true;
    [SerializeField] private int playerTeamId = 0;
    public IReadOnlyList<UnitView> Selected => _selected;

    private readonly List<UnitView> _selected = new();

    // Input.mousePosition относится к Game View, поэтому сохраняем её из Update
    private Vector3 lastMousePos;
    private bool hasMousePos;

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    private void Update()
    {
        // Запоминаем позицию мыши в координатах экрана (Game View)
        lastMousePos = Input.mousePosition;
        hasMousePos = true;

        if (Input.GetMouseButtonDown(0))
        {
            bool add = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            TrySelectUnderMouse(add);
        }
    }

    private void TrySelectUnderMouse(bool add)
    {
        if (cam == null) return;
        
        _selected.RemoveAll(u => u == null);
        
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, unitMask))
        {
            UnitView uv = hit.collider.GetComponentInParent<UnitView>();
            if (uv == null) return;

            if (!add) ClearSelection();

            if (_selected.Contains(uv))
            {
                if (add)
                {
                    uv.SetSelected(false);
                    _selected.Remove(uv);
                }
            }
            else
            {
                uv.SetSelected(true);
                _selected.Add(uv);
            }
        }
        else
        {
            if (!add) ClearSelection();
        }

        var squad = FindFirstObjectByType<SquadController>();
        squad?.SetFromSelection(_selected);
    }

    public void ClearSelection()
    {
        for (int i = _selected.Count - 1; i >= 0; i--)
        {
            UnitView uv = _selected[i];

            // Если юнит уже уничтожен — просто убираем из списка
            if (uv == null)
            {
                _selected.RemoveAt(i);
                continue;
            }

            uv.SetSelected(false);
            _selected.RemoveAt(i);
        }
    }

    private void OnDrawGizmos()
    {
        if (!debugDrawRay) return;
        if (cam == null) return;
        if (!hasMousePos) return;

        Ray ray = cam.ScreenPointToRay(lastMousePos);

        float maxDist = 1000f;
        bool hitUnit = Physics.Raycast(ray, out RaycastHit hit, maxDist, unitMask);

        if (hitUnit)
        {
            // Точка попадания (видно всегда)
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(hit.point, 0.35f);

            // Короткий сегмент луча прямо у точки попадания
            Gizmos.color = Color.green;
            Vector3 p0 = hit.point;
            Vector3 p1 = hit.point - ray.direction * 6f;
            Gizmos.DrawLine(p0, p1);

            // Нормаль поверхности (куда "смотрит" коллайдер в точке попадания)
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(hit.point, hit.point + hit.normal * 3f);
        }
        else
        {
            // Если не попали — показываем короткий сегмент луча вперёд от камеры
            Gizmos.color = Color.red;
            Vector3 origin = cam.transform.position;
            Gizmos.DrawLine(origin, origin + ray.direction * 20f);
        }
    }


    public void AddToSelection(UnitView uv)
    {
        if (uv == null) return;
        if (_selected.Contains(uv)) return;

        // фильтр по своей команде
        if (selectOnlyPlayerTeam)
        {
            var team = uv.GetComponent<Team>();
            if (team == null || team.teamId != playerTeamId) return;
        }

        uv.SetSelected(true);
        _selected.Add(uv);
    }

    public void RemoveFromSelection(UnitView uv)
    {
        if (uv == null) return;
        if (!_selected.Contains(uv)) return;

        uv.SetSelected(false);
        _selected.Remove(uv);
    }
}
