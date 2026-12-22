using UnityEngine;

/// <summary>
/// Inspector-authored settings used to present an enemy and initialize its battle.
/// </summary>
public class EnemySetting : MonoBehaviour
{
    public string enemyName;
    public int level;
    public int startingHp;

    public float duration;
    public AnimationCurve animationCurve;
    public float spriteSize;
}
