using System;
using UnityEngine;

/// <summary>
/// Area display information. This value contains no Unity scene behavior.
/// </summary>
[Serializable]
public sealed class Area
{
    public string Name => name;
    public string Subtitle => subtitle;

    // Unity serializes these fields when Area is embedded in an adapter.
    [SerializeField] private string name;
    [SerializeField] private string subtitle;

    public Area(string name, string subtitle)
    {
        this.name = name;
        this.subtitle = subtitle;
    }
}
