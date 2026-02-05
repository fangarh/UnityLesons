using UnityEngine;

public class UnitUiBootstrap : MonoBehaviour
{
    [SerializeField] private GameObject hpBarPrefab;

    private void Start()
    {
        if (hpBarPrefab == null)
        {
            Debug.LogError($"[UnitUiBootstrap] hpBarPrefab is NULL on {name}");
            return;
        }

        // Ищем UnitCombat НЕ в родителях, а в детях тоже (на случай если он не на корне)
        var combat = GetComponent<UnitCombat>();
        if (combat == null)
            combat = GetComponentInChildren<UnitCombat>(true);

        if (combat == null)
            Debug.LogError($"[UnitUiBootstrap] UnitCombat not found on '{name}' or its children.");

        var bar = Instantiate(hpBarPrefab);
        bar.transform.SetParent(transform, false);

        var rt = bar.GetComponent<RectTransform>();
        if (rt != null)
            rt.anchoredPosition3D = Vector3.zero;

        var hb = bar.GetComponent<UnitHealthBar>();
        if (hb != null && combat != null)
            hb.Init(combat);

        Debug.Log($"[UnitUiBootstrap] Created HPBar '{bar.name}' under '{bar.transform.parent.name}' for '{name}'. Combat={(combat != null)}");
    }
}
