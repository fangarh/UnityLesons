using UnityEngine;
using System.Collections;

namespace Assets._Project.Code
{
	public class BoxSelectionController: MonoBehaviour
	{
        [Header("Refs")]
        [SerializeField] private SelectionController selection;
        [SerializeField] private Camera cam;
        [SerializeField] private RectTransform selectionBox;

        [Header("Tuning")]
        [SerializeField] private float dragThresholdPixels = 8f;

        private Vector2 startPos;
        private bool dragging;

        private void UpdateSelectionBox(Vector2 start, Vector2 end)
        {
            Vector2 min = Vector2.Min(start, end);
            Vector2 max = Vector2.Max(start, end);

            selectionBox.anchoredPosition = min;
            selectionBox.sizeDelta = max - min;
        }

        private void Awake()
        {
            if (selection == null) selection = FindFirstObjectByType<SelectionController>();
            if (cam == null) cam = Camera.main;

            if (selectionBox != null)
                selectionBox.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (selection == null || cam == null || selectionBox == null) return;

            if (Input.GetMouseButtonDown(0))
            {
                startPos = Input.mousePosition;
                dragging = false;
            }

            if (Input.GetMouseButton(0))
            {
                Vector2 cur = Input.mousePosition;

                if (!dragging && Vector2.Distance(cur, startPos) >= dragThresholdPixels)
                {
                    dragging = true;
                    selectionBox.gameObject.SetActive(true);
                }

                if (dragging)
                    UpdateSelectionBox(startPos, cur);
            }

            if (Input.GetMouseButtonUp(0))
            {
                if (dragging)
                {
                    bool add = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

                    if (!add)
                        selection.ClearSelection();

                    SelectUnitsInBox(startPos, (Vector2)Input.mousePosition, add);

                    selectionBox.gameObject.SetActive(false);
                    dragging = false;
                }
            }
        }

        private void SelectUnitsInBox(Vector2 start, Vector2 end, bool add)
        {
            Rect rect = GetScreenRect(start, end);

            // Ищем все UnitView в сцене (для MVP нормально).
            // Позже оптимизируем (менеджер юнитов / spatial grid / squads).
            UnitView[] units = FindObjectsByType<UnitView>(FindObjectsSortMode.None);

            for (int i = 0; i < units.Length; i++)
            {
                UnitView uv = units[i];
                if (uv == null) continue;

                Vector3 screen = cam.WorldToScreenPoint(uv.transform.position);

                // Если объект за камерой — пропускаем
                if (screen.z < 0f) continue;

                // WorldToScreenPoint даёт координаты, где (0,0) — низ экрана
                Vector2 p = new Vector2(screen.x, screen.y);

                if (rect.Contains(p))
                {
                    // Если Shift и юнит уже выбран — снимаем (toggle)
                    if (add && uv.IsSelected)
                        selection.RemoveFromSelection(uv);
                    else
                        selection.AddToSelection(uv);
                }
            }
        }

        private static Rect GetScreenRect(Vector2 a, Vector2 b)
        {
            Vector2 min = Vector2.Min(a, b);
            Vector2 max = Vector2.Max(a, b);
            return new Rect(min, max - min);
        }
    }
}