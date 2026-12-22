using System;

/// <summary>
/// Immutable description of a mission shown at a specific turn.
/// </summary>
public sealed class Mission : IEquatable<Mission>
{
    public int Turn { get; }
    public string Title { get; }
    public string Description { get; }

    public Mission(int turn, string title, string description)
    {
        if (turn < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(turn), "Mission turn must be at least 1.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Mission title cannot be empty.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Mission description cannot be empty.", nameof(description));
        }

        Turn = turn;
        Title = title;
        Description = description;
    }

    public bool Equals(Mission other)
    {
        return other != null
            && Turn == other.Turn
            && Title == other.Title
            && Description == other.Description;
    }

    public override bool Equals(object obj)
    {
        return Equals(obj as Mission);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = Turn;
            hash = (hash * 397) ^ StringComparer.Ordinal.GetHashCode(Title);
            hash = (hash * 397) ^ StringComparer.Ordinal.GetHashCode(Description);
            return hash;
        }
    }
}
