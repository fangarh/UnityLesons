using UnityEngine;
using UnityEngine.UI;

public class UnitHealthBar : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private UnitCombat combat;
    [SerializeField] private Vector3 localOffset = new Vector3(0f, 2.2f, 0f);

    [Header("UI")]
    [SerializeField] private Image fillImage;
    [SerializeField] private Text hpText;

    private RectTransform rect;
    private Camera cam;

    public void Init(UnitCombat c)
    {
        combat = c;

        if (combat != null)
        {
            combat.OnHpChanged -= HandleHpChanged;
            combat.OnHpChanged += HandleHpChanged;
            HandleHpChanged(combat.maxHp, combat.hp);
        }
    }

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        cam = Camera.main;

        // Если Init не вызвали — попробуем найти, но без спама
        if (combat == null)
            combat = GetComponentInParent<UnitCombat>(true);

        if (combat != null)
        {
            combat.OnHpChanged += HandleHpChanged;
            HandleHpChanged(combat.maxHp, combat.hp);
        }
        else
        {
            Debug.LogError($"HPBar: UnitCombat not found. My path = {GetHierarchyPath(transform)}");
        }
    }

    private void OnDestroy()
    {
        if (combat != null)
            combat.OnHpChanged -= HandleHpChanged;
    }

    private void LateUpdate()
    {
        if (rect == null) return;

        rect.anchoredPosition3D = localOffset;

        if (cam != null)
            rect.rotation = cam.transform.rotation;
    }

    private void HandleHpChanged(float maxHp, float hp)
    {
        float t = maxHp <= 0f ? 0f : Mathf.Clamp01(hp / maxHp);
        if (fillImage != null) fillImage.fillAmount = t;

        var opt = GameOptionsManager.Instance != null ? GameOptionsManager.Instance.Options : null;
        bool showNumbers = opt != null && opt.showHpNumbers;

        if (hpText != null)
        {
            hpText.enabled = showNumbers;
            if (showNumbers)
                hpText.text = $"{Mathf.CeilToInt(hp)}/{Mathf.CeilToInt(maxHp)}";
        }
    }

    private static string GetHierarchyPath(Transform t)
    {
        string path = t.name;
        while (t.parent != null)
        {
            t = t.parent;
            path = t.name + "/" + path;
        }
        return path;
    }
}
