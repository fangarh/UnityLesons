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
        renderers = GetComponentsInChildren<Renderer>();
    }

    public void SetSelected(bool selected)
    {
        IsSelected = selected;
        ApplyMaterial(selected ? selectedMaterial : normalMaterial);
    }

    private void ApplyMaterial(Material mat)
    {
        if (renderers == null || renderers.Length == 0)
            renderers = GetComponentsInChildren<Renderer>();

        foreach (var r in renderers)
        {
            // Важно: material создаёт инстанс, это нормально для MVP
            r.material = mat;
        }
    }
}
