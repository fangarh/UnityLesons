using UnityEngine;

public class CommandMarker : MonoBehaviour
{
    [SerializeField] private float lifeTime = 0.6f;
    [SerializeField] private float growSpeed = 6f;

    private float t;

    private void Update()
    {
        t += Time.deltaTime;

        float s = 1f + t * growSpeed;
        transform.localScale = new Vector3(s, transform.localScale.y, s);

        if (t >= lifeTime)
            Destroy(gameObject);
    }
}
