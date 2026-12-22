using UnityEngine;

/// <summary>
/// Owns the in-memory PlayerProfile for the lifetime of its scene object.
/// This component is an application boundary; PlayerProfile itself stays Unity-independent.
/// </summary>
public sealed class PlayerProfileContext : MonoBehaviour
{
    public PlayerProfile Profile { get; private set; }

    public void ChangeName(PlayerName name)
    {
        if (name == null)
        {
            Debug.LogError("Player name cannot be null.", this);
            return;
        }

        if (Profile == null)
        {
            Profile = new PlayerProfile(name, new PlayerLevel(1), new PlayerXp(0));
            return;
        }

        Profile.ChangeName(name);
    }

    public void ChangeLevel(int level)
    {
        if (Profile == null)
        {
            Debug.LogError("PlayerProfile must be initialized before changing the level.", this);
            return;
        }

        try
        {
            Profile.ChangeLevel(new PlayerLevel(level));
        }
        catch (System.ArgumentOutOfRangeException exception)
        {
            Debug.LogError(exception.Message, this);
        }
    }

    public void ChangeXp(int xp)
    {
        if (Profile == null)
        {
            Debug.LogError("PlayerProfile must be initialized before changing XP.", this);
            return;
        }

        try
        {
            Profile.ChangeXp(new PlayerXp(xp));
        }
        catch (System.ArgumentOutOfRangeException exception)
        {
            Debug.LogError(exception.Message, this);
        }
    }

}
