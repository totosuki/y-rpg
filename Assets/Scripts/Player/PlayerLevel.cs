using System;

/// <summary>
/// The player's persistent level.
/// </summary>
public sealed class PlayerLevel
{
    public int Value { get; }

    public PlayerLevel(int value)
    {
        if (value < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Player level must be at least 1.");
        }

        Value = value;
    }
}
