using UnityEngine;

[RequireComponent(typeof(Collider))]
public class UnitView : MonoBehaviour
{
    [SerializeField] private Renderer[] renderers;
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material selectedMaterial;

    public bool IsSelected { get; private set; }

    private void Reset()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
    }

    private void Awake()
    {
        // Если забыли заполнить renderers в инспекторе — найдём автоматически
        if (renderers == null || renderers.Length == 0)
            renderers = GetComponentsInChildren<Renderer>(true);
    }

    public void SetSelected(bool selected)
    {
        IsSelected = selected;

        // Если объект уже уничтожается/уничтожен — не трогаем материалы
        if (!this) return;

        ApplyMaterial(selected ? selectedMaterial : normalMaterial);
    }

    private void ApplyMaterial(Material mat)
    {
        if (mat == null) return;

        if (renderers == null || renderers.Length == 0)
            renderers = GetComponentsInChildren<Renderer>(true);

        for (int i = 0; i < renderers.Length; i++)
        {
            var r = renderers[i];

            // Renderer мог быть уничтожен вместе с объектом/ребёнком
            if (r == null) continue;

            // Для MVP можно использовать material (создаёт инстанс).
            // Позже заменим на MaterialPropertyBlock для производительности.
            r.material = mat;
        }
    }
}
