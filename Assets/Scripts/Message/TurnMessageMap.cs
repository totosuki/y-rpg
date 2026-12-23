using System;
using System.Collections.Generic;

/// <summary>
/// Maps each game turn to the Fungus message key configured for that turn.
/// Configuration entries use the existing key[turn], key[start:end], or key[id,id] format.
/// </summary>
public sealed class TurnMessageMap
{
    private readonly Dictionary<int, string> messageByTurn;

    private TurnMessageMap(Dictionary<int, string> messageByTurn)
    {
        this.messageByTurn = messageByTurn;
    }

    public static TurnMessageMap Parse(IEnumerable<string> entries)
    {
        var messageByTurn = new Dictionary<int, string>();

        foreach (string entry in entries)
        {
            if (string.IsNullOrWhiteSpace(entry))
                throw new FormatException("Turn message entry cannot be empty.");

            int openBracket = entry.IndexOf('[');
            if (openBracket <= 0 || !entry.EndsWith("]", StringComparison.Ordinal))
                throw new FormatException("Expected messageKey[turns], got: " + entry);

            string messageKey = entry.Substring(0, openBracket).Trim();
            string turnExpression = entry.Substring(openBracket + 1, entry.Length - openBracket - 2);
            if (messageKey.Length == 0 || turnExpression.Length == 0)
                throw new FormatException("Message key and turn list are required: " + entry);

            if (turnExpression.Contains(":"))
            {
                string[] range = turnExpression.Split(':');
                if (range.Length != 2)
                    throw new FormatException("Expected start:end range: " + entry);

                int firstTurn = ParseTurn(range[0], entry);
                int lastTurn = ParseTurn(range[1], entry);
                if (lastTurn < firstTurn)
                    throw new FormatException("Turn range end must not precede its start: " + entry);

                for (int turn = firstTurn; turn <= lastTurn; turn++)
                    messageByTurn[turn] = messageKey;
            }
            else
            {
                string[] turns = turnExpression.Split(',');
                foreach (string turnText in turns)
                    messageByTurn[ParseTurn(turnText, entry)] = messageKey;
            }
        }

        return new TurnMessageMap(messageByTurn);
    }

    public string GetMessageKey(int turn)
    {
        string messageKey;
        return messageByTurn.TryGetValue(turn, out messageKey) ? messageKey : null;
    }

    private static int ParseTurn(string turnText, string entry)
    {
        int turn;
        if (!int.TryParse(turnText.Trim(), out turn))
            throw new FormatException("Invalid turn number in entry: " + entry);

        return turn;
    }
}
