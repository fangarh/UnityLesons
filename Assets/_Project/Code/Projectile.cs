using UnityEngine;

public class Projectile : MonoBehaviour
{
    private UnitCombat target;
    private float damage;
    private float speed;
    private Vector3 from;

    public void Init(UnitCombat target, float damage, float speed, Vector3 from)
    {
        this.target = target;
        this.damage = damage;
        this.speed = speed;
        this.from = from;
    }

    private void Update()
    {
        if (target == null || !target.IsAlive)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 aim = target.transform.position + Vector3.up * 1.2f;
        Vector3 pos = transform.position;

        Vector3 to = aim - pos;
        float dist = to.magnitude;
        if (dist < 0.2f)
        {
            target.TakeDamage(damage, from);
            Destroy(gameObject);
            return;
        }

        Vector3 dir = to / dist;
        transform.position = pos + dir * speed * Time.deltaTime;
    }
}
