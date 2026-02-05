using UnityEngine;

[CreateAssetMenu(menuName = "Eirheim/Config/Game Options", fileName = "GameOptions")]
public class GameOptions : ScriptableObject
{
    [Header("UI")]
    public bool showHpNumbers = false;
    public bool showDamageNumbers = true;

    [Header("FX")]
    public bool enableHitFlash = true;
    public bool enableTracers = true;
    public bool enableProjectiles = true;
}