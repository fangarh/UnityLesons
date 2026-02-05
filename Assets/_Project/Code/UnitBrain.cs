using Assets._Project.Code;
using UnityEngine;

[RequireComponent(typeof(UnitMover))]
[RequireComponent(typeof(UnitCombat))]
[RequireComponent(typeof(Team))]
public class UnitBrain : MonoBehaviour
{
    public enum OrderMode
    {
        Move,       // строгое движение, игнорировать врагов
        AttackMove, // движение + поиск и атака врагов
        Hold        // стоять, не двигаться, атаковать только в радиусе оружия
    }

    [Header("Sensing")]
    [SerializeField] private float aggroRadius = 8f;

    private UnitMover mover;
    private UnitCombat combat;
    private Team team;

    private OrderMode mode = OrderMode.AttackMove;

    private Vector3 orderTarget;
    private bool hasOrderTarget;

    private UnitCombat currentTarget;  // “обычная” цель, найденная сенсингом
    private UnitCombat forcedTarget;   // цель фокус-атаки (X+ПКМ)

    private void Awake()
    {
        mover = GetComponent<UnitMover>();
        combat = GetComponent<UnitCombat>();
        team = GetComponent<Team>();
    }

    private void Update()
    {
        if (!combat.IsAlive)
            return;

        // 1) Фокус-цель (forcedTarget) имеет высший приоритет, пока жива
        if (forcedTarget != null && forcedTarget.IsAlive)
        {
            EngageTarget(forcedTarget, allowChase: true);
            return;
        }
        forcedTarget = null;

        // 2) Режим Hold: стоим на месте, не преследуем
        if (mode == OrderMode.Hold)
        {
            // Остановиться
            mover.SetMoveTarget(transform.position);

            // Атакуем только если враг уже в радиусе оружия
            UnitCombat inWeaponRange = FindEnemyInRange(combat.range + 0.05f);
            if (inWeaponRange != null)
            {
                combat.Attack(inWeaponRange, transform.position);
            }
            return;
        }

        // 3) Режим Move: игнорируем врагов вообще
        if (mode == OrderMode.Move)
        {
            currentTarget = null;

            if (hasOrderTarget)
                mover.SetMoveTarget(orderTarget);

            return;
        }

        // 4) AttackMove: если есть текущая цель — работаем с ней
        if (mode == OrderMode.AttackMove && currentTarget != null && currentTarget.IsAlive)
        {
            EngageTarget(currentTarget, allowChase: true);
            return;
        }

        currentTarget = null;

        // Ищем врага поблизости
        if (mode == OrderMode.AttackMove)
        {
            UnitCombat found = FindEnemyInRange(aggroRadius);
            if (found != null)
            {
                currentTarget = found;
                EngageTarget(currentTarget, allowChase: true);
                return;
            }
        }

        // Целей нет — идём к точке приказа
        if (hasOrderTarget)
            mover.SetMoveTarget(orderTarget);
    }


    private void EngageTarget(UnitCombat target, bool allowChase)
    {
        if (target == null || !target.IsAlive)
            return;

        float dist = DistanceXZ(transform.position, target.transform.position);

        if (dist <= combat.range)
        {
            mover.SetMoveTarget(transform.position);
            combat.Attack(target, transform.position);
        }
        else
        {
            if (allowChase)
                mover.SetMoveTarget(target.transform.position);
            else
                mover.SetMoveTarget(transform.position);
        }
    }



    /// <summary>Приказ движения: Move или AttackMove к точке.</summary>
    public void IssueOrder(Vector3 targetPoint, OrderMode orderMode)
    {
        mode = orderMode;
        orderTarget = targetPoint;
        hasOrderTarget = true;

        // новый приказ — сброс целей
        currentTarget = null;
        forcedTarget = null;
    }

    /// <summary>Приказ стоять на месте (Hold).</summary>
    public void IssueHold()
    {
        mode = OrderMode.Hold;
        hasOrderTarget = false;

        currentTarget = null;
        forcedTarget = null;

        mover.SetMoveTarget(transform.position);
    }

    /// <summary>Фокус-атака по конкретной цели.</summary>
    public void IssueFocusAttack(UnitCombat target)
    {
        if (target == null || !target.IsAlive) return;

        mode = OrderMode.AttackMove;
        hasOrderTarget = false;

        forcedTarget = target;
        currentTarget = null;
    }

    private UnitCombat FindEnemyInRange(float radius)
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius);
        float bestDist = float.MaxValue;
        UnitCombat best = null;

        for (int i = 0; i < hits.Length; i++)
        {
            Collider h = hits[i];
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
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }
}
