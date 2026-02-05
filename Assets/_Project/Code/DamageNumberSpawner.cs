using UnityEngine;

public class DamageNumberSpawner : MonoBehaviour
{
    [SerializeField] private UnitCombat combat;
    [SerializeField] private DamageNumber prefab;
    [SerializeField] private Vector3 offset = new Vector3(0, 2.5f, 0);

    private void Awake()
    {
        if (combat == null)
            combat = GetComponent<UnitCombat>();

        if (combat != null)
            combat.OnDamaged += OnDamaged;
    }

    private void OnDestroy()
    {
        if (combat != null)
            combat.OnDamaged -= OnDamaged;
    }

    private void OnDamaged(float amount, Vector3 hitFrom)
    {
        var opt = GameOptionsManager.Instance != null ? GameOptionsManager.Instance.Options : null;
        if (opt != null && !opt.showDamageNumbers) return;
        if (prefab == null) return;

        Vector3 worldPos = transform.position + offset;

        // 🔥 КРИТИЧНО: parent = null
        DamageNumber dn = Instantiate(prefab, worldPos, Quaternion.identity, null);
        dn.SetValue(amount);
    }
}
