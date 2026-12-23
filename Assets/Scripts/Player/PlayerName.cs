using System;

public sealed class PlayerName
{
    public string Value { get; }

    public PlayerName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("名前が入力されていません。");

        Value = value.Trim();
    }
}
