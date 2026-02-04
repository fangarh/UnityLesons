using Assets._Project.Code;
using UnityEngine;

public class UnitSpawner : MonoBehaviour
{
    [SerializeField] private GameObject unitPrefab;

    [Header("Counts")]
    [SerializeField] private int playerCount = 20;
    [SerializeField] private int enemyCount = 20;

    [Header("Spawn")]
    [SerializeField] private float spread = 12f;
    [SerializeField] private Vector3 playerCenter = new Vector3(-20f, 1f, 0f);
    [SerializeField] private Vector3 enemyCenter = new Vector3(20f, 1f, 0f);


    private void Start()
    {
        if (unitPrefab == null)
        {
            Debug.LogError("UnitSpawner: unitPrefab is not set.");
            return;
        }

        SpawnGroup(playerCount, playerCenter, teamId: 0);
        SpawnGroup(enemyCount, enemyCenter, teamId: 1);
    }

    private void SpawnGroup(int count, Vector3 center, int teamId)
    {
        for (int i = 0; i < count; i++)
        {
            Vector2 r = Random.insideUnitCircle * spread;
            Vector3 pos = new Vector3(center.x + r.x, center.y, center.z + r.y);

            GameObject go = Instantiate(unitPrefab, pos, Quaternion.identity);

            Team team = go.GetComponent<Team>();
            if (team != null) team.teamId = teamId;

            // Чуть-чуть отличим врага по цвету (опционально, быстро)
            UnitView view = go.GetComponent<UnitView>();
            if (view != null && teamId == 1)
            {
                // Для MVP: делаем врагов "выделенными" визуально? Нельзя: это ломает selection.
                // Поэтому просто перекрасим нормальный материал через Renderer напрямую:
                var rens = go.GetComponentsInChildren<Renderer>();
                foreach (var rr in rens)
                {
                    rr.material.color = new Color(1f, 0.35f, 0.35f);
                }
            }
        }
    }

}
