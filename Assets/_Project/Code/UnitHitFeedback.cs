using System.Collections;
using UnityEngine;

public class UnitHitFeedback : MonoBehaviour
{
    [SerializeField] private UnitCombat combat;
    [SerializeField] private Renderer[] renderers;

    [Header("Flash")]
    [SerializeField] private float flashTime = 0.08f;

    [Header("Micro Knockback")]
    [SerializeField] private float knockbackDistance = 0.12f;
    [SerializeField] private float knockbackTime = 0.06f;

    private MaterialPropertyBlock mpb;
    private static readonly int ColorId = Shader.PropertyToID("_BaseColor"); // URP/Lit
    private Color[] originalColors;

    private void Awake()
    {
        if (combat == null) combat = GetComponent<UnitCombat>();
        if (renderers == null || renderers.Length == 0)
            renderers = GetComponentsInChildren<Renderer>(true);

        mpb = new MaterialPropertyBlock();
        originalColors = new Color[renderers.Length];

        // запомним исходный цвет
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;
            originalColors[i] = renderers[i].sharedMaterial != null ? renderers[i].sharedMaterial.color : Color.white;
        }

        if (combat != null)
            combat.OnDamaged += OnDamaged;
    }

    private void OnDestroy()
    {
        if (combat != null)
            combat.OnDamaged -= OnDamaged;
    }

    private void OnDamaged(float amount, Vector3 hitFromWorld)
    {
        var opt = GameOptionsManager.Instance != null ? GameOptionsManager.Instance.Options : null;

        if (opt == null || opt.enableHitFlash)
            StartCoroutine(FlashRoutine());

        StartCoroutine(KnockbackRoutine(hitFromWorld));
    }

    private IEnumerator FlashRoutine()
    {
        // flash white
        for (int i = 0; i < renderers.Length; i++)
        {
            var r = renderers[i];
            if (r == null) continue;

            r.GetPropertyBlock(mpb);
            mpb.SetColor(ColorId, Color.white);
            r.SetPropertyBlock(mpb);
        }

        yield return new WaitForSeconds(flashTime);

        // clear property block -> вернёт материал
        for (int i = 0; i < renderers.Length; i++)
        {
            var r = renderers[i];
            if (r == null) continue;

            r.SetPropertyBlock(null);
        }
    }

    private IEnumerator KnockbackRoutine(Vector3 hitFromWorld)
    {
        Vector3 pos0 = transform.position;

        Vector3 dir = (pos0 - hitFromWorld);
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) yield break;
        dir.Normalize();

        Vector3 pos1 = pos0 + dir * knockbackDistance;

        float t = 0f;
        while (t < knockbackTime)
        {
            t += Time.deltaTime;
            float a = t / knockbackTime;
            transform.position = Vector3.Lerp(pos0, pos1, a);
            yield return null;
        }

        // вернёмся обратно
        t = 0f;
        while (t < knockbackTime)
        {
            t += Time.deltaTime;
            float a = t / knockbackTime;
            transform.position = Vector3.Lerp(pos1, pos0, a);
            yield return null;
        }
    }
}
