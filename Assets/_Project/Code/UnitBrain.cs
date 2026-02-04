using UnityEngine;
using System.Collections;

namespace Assets._Project.Code
{

    [RequireComponent(typeof(UnitMover))]
    [RequireComponent(typeof(UnitCombat))]
    [RequireComponent(typeof(Team))]
    public class UnitBrain: MonoBehaviour
	{
        public enum OrderMode
        {
            Move,
            AttackMove
        }

        [Header("Sensing")]
        [SerializeField] private float aggroRadius = 8f;

        private UnitMover mover;
        private UnitCombat combat;
        private Team team;

        private OrderMode mode = OrderMode.Move;
        private Vector3 orderTarget;
        private bool hasOrderTarget;

        private UnitCombat currentTarget;

        private void Awake()
        {
            mover = GetComponent<UnitMover>();
            combat = GetComponent<UnitCombat>();
            team = GetComponent<Team>();
        }

        private void Update()
        {
            if (!combat.IsAlive) return;

            // Если есть цель и она жива — работаем с ней
            if (currentTarget != null && currentTarget.IsAlive)
            {
                float dist = DistanceXZ(transform.position, currentTarget.transform.position);

                if (dist <= combat.range)
                {
                    // в радиусе атаки: стоим и бьём
                    mover.SetMoveTarget(transform.position);
                    combat.Attack(currentTarget);
                }
                else
                {
                    // догоняем
                    mover.SetMoveTarget(currentTarget.transform.position);
                }

                return;
            }

            currentTarget = null;

            // В AttackMove режиме — ищем врага рядом
            if (mode == OrderMode.AttackMove)
            {
                UnitCombat found = FindEnemyInRange(aggroRadius);
                if (found != null)
                {
                    currentTarget = found;
                    return;
                }
            }

            // Идём к приказной точке, если она есть
            if (hasOrderTarget)
            {
                mover.SetMoveTarget(orderTarget);
            }
        }

        public void IssueOrder(Vector3 targetPoint, OrderMode orderMode)
        {
            mode = orderMode;
            orderTarget = targetPoint;
            hasOrderTarget = true;

            // при новом приказе сбрасываем цель
            currentTarget = null;
        }

        private UnitCombat FindEnemyInRange(float radius)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, radius);
            float bestDist = float.MaxValue;
            UnitCombat best = null;

            foreach (var h in hits)
            {
                if (h == null) continue;

                Team t = h.GetComponentInParent<Team>();
                if (t == null || t.teamId == team.teamId) continue;

                UnitCombat uc = h.GetComponentInParent<UnitCombat>();
                if (uc == null || !uc.IsAlive) continue;

                float d = DistanceXZ(transform.position, uc.transform.position);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = uc;
                }
            }

            return best;
        }

        private static float DistanceXZ(Vector3 a, Vector3 b)
        {
            a.y = 0f; b.y = 0f;
            return Vector3.Distance(a, b);
        }
    }
}