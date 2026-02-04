using UnityEngine;
using System.Collections;

namespace Assets._Project.Code
{
	public class UnitCombat: MonoBehaviour
	{
        [Header("Stats")]
        public float maxHp = 100f;
        public float damage = 12f;
        public float range = 2.0f;          // 2 = ближний бой, 6-10 = дальний
        public float attackCooldown = 1.0f;

        [Header("Runtime")]
        public float hp;

        private float nextAttackTime;

        private void Awake()
        {
            hp = maxHp;
        }

        public bool IsAlive => hp > 0f;

        public bool CanAttackNow => Time.time >= nextAttackTime;

        public void TakeDamage(float amount)
        {
            hp -= amount;
            if (hp <= 0f)
            {
                hp = 0f;
                Destroy(gameObject);
            }
        }

        public void Attack(UnitCombat target)
        {
            if (target == null || !target.IsAlive) return;
            if (!CanAttackNow) return;

            nextAttackTime = Time.time + attackCooldown;
            target.TakeDamage(damage);
        }
    }
}