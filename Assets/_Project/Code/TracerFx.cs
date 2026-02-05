using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class TracerFx : MonoBehaviour
{
    [SerializeField] private float life = 0.06f;
    private float t;

    public void Init(Vector3 a, Vector3 b)
    {
        var lr = GetComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.SetPosition(0, a);
        lr.SetPosition(1, b);
    }

    private void Update()
    {
        t += Time.deltaTime;
        if (t >= life) Destroy(gameObject);
    }
}
