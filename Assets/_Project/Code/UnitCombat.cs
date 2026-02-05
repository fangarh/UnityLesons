using System;
using UnityEngine;

public class UnitCombat : MonoBehaviour
{
    [Header("Stats")]
    public float maxHp = 100f;
    public float damage = 12f;
    public float range = 2.0f;          // <= 2-3 обычно мили, >= 5-10 дальник
    public float attackCooldown = 1.0f;

    [Header("Attack Type")]
    public bool ranged = false;
    public GameObject projectilePrefab;  // для дальника
    public float projectileSpeed = 18f;

    [Header("Runtime")]
    public float hp;

    private float nextAttackTime;

    public bool IsAlive => hp > 0f;
    public bool CanAttackNow => Time.time >= nextAttackTime;

    // maxHp, hp
    public event Action<float, float> OnHpChanged;

    // amount, hitFromWorld
    public event Action<float, Vector3> OnDamaged;

    private void Awake()
    {
        hp = maxHp;
        OnHpChanged?.Invoke(maxHp, hp);
    }

    public void TakeDamage(float amount, Vector3 hitFromWorld)
    {
        if (!IsAlive) return;

        hp -= amount;
        if (hp < 0f) hp = 0f;

        OnDamaged?.Invoke(amount, hitFromWorld);
        OnHpChanged?.Invoke(maxHp, hp);

        if (hp <= 0f)
        {
            Destroy(gameObject);
        }
    }

    public void Attack(UnitCombat target, Vector3 attackerWorldPos)
    {
        if (target == null || !target.IsAlive) return;
        if (!CanAttackNow) return;

        nextAttackTime = Time.time + attackCooldown;

        // мили: мгновенный урон + трассер/удар
        if (!ranged)
        {
            // FX можно повесить на отдельный компонент (ниже будет)
            var opt = GameOptionsManager.Instance != null ? GameOptionsManager.Instance.Options : null;
            if (opt == null || opt.enableTracers)
                Debug.DrawLine(attackerWorldPos + Vector3.up * 1.1f, target.transform.position + Vector3.up * 1.1f, Color.white, 0.06f);

            target.TakeDamage(damage, attackerWorldPos);
            return;
        }

        // дальник: снаряд (если включено)
        if (projectilePrefab != null)
        {
            var options = GameOptionsManager.Instance != null ? GameOptionsManager.Instance.Options : null;
            bool allowProj = options == null || options.enableProjectiles;

            if (allowProj)
            {
                GameObject go = Instantiate(projectilePrefab, attackerWorldPos + Vector3.up * 1.2f, Quaternion.identity);
                Projectile p = go.GetComponent<Projectile>();
                if (p != null)
                    p.Init(target, damage, projectileSpeed, attackerWorldPos);
                else
                {
                    // fallback: если забыли компонент Projectile
                    Destroy(go);
                    target.TakeDamage(damage, attackerWorldPos);
                }
                return;
            }
        }

        // fallback: если снарядов нет/выключены
        target.TakeDamage(damage, attackerWorldPos);
    }
}
