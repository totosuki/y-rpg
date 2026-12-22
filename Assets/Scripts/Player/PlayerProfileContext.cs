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
            Profile = new PlayerProfile(name);
            return;
        }

        Profile.ChangeName(name);
    }
}
