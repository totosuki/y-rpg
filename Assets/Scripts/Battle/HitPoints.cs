using System;

/// <summary>
/// Immutable value object for a current HP amount.
/// </summary>
public readonly struct HitPoints : IEquatable<HitPoints>
{
    public int Value { get; }

    public HitPoints(int value)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(nameof(value), "HP cannot be negative.");

        Value = value;
    }

    public HitPoints TakeDamage(int damage)
    {
        if (damage < 0)
            throw new ArgumentOutOfRangeException(nameof(damage), "Damage cannot be negative.");

        return new HitPoints(Math.Max(0, Value - damage));
    }

    public bool Equals(HitPoints other) => Value == other.Value;

    public override bool Equals(object obj) => obj is HitPoints other && Equals(other);

    public override int GetHashCode() => Value;

    public static bool operator ==(HitPoints left, HitPoints right) => left.Equals(right);

    public static bool operator !=(HitPoints left, HitPoints right) => !left.Equals(right);
}
