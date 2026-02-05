using UnityEngine;
using UnityEngine.UI;

public class DamageNumber : MonoBehaviour
{
    [SerializeField] private Text text;
    [SerializeField] private float lifeTime = 0.9f;
    [SerializeField] private float floatSpeed = 1.0f;

    private float t;
    private Camera cam;

    public void SetValue(float dmg)
    {
        if (text != null)
            text.text = Mathf.CeilToInt(dmg).ToString();
    }

    private void Awake()
    {
        cam = Camera.main;

        // На случай если забыли назначить Text
        if (text == null)
            text = GetComponentInChildren<Text>(true);

        // Рисуем поверх (часто помогает)
        var canvas = GetComponentInChildren<Canvas>(true);
        if (canvas != null)
        {
            canvas.overrideSorting = true;
            canvas.sortingOrder = 600;
        }
    }

    private void LateUpdate()
    {
        t += Time.deltaTime;

        transform.position += Vector3.up * (floatSpeed * Time.deltaTime);

        if (cam != null)
        {
            // Самый надёжный вариант: повторяем ориентацию камеры
            transform.rotation = cam.transform.rotation;
        }

        if (t >= lifeTime)
            Destroy(gameObject);
    }
}
