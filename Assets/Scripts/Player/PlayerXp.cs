using System;

/// <summary>
/// The player's current XP within the current level.
/// </summary>
public sealed class PlayerXp
{
    public int Value { get; }

    public PlayerXp(int value)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "XP cannot be negative.");
        }

        Value = value;
    }
}
