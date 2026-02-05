using UnityEngine;

public class GameOptionsManager : MonoBehaviour
{
    public static GameOptionsManager Instance { get; private set; }

    [SerializeField] private GameOptions options;
    public GameOptions Options => options;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
}
