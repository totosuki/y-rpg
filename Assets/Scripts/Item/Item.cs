using System;
using UnityEngine;

/// <summary>
/// Immutable description of an item in the game.
/// </summary>
public sealed class Item : IEquatable<Item>
{
    public int Id { get; }
    public string Name { get; }
    public string Description { get; }
    public Sprite Image { get; }

    public Item(int id, string name, string description, Sprite image)
    {
        if (id < 0)
            throw new ArgumentOutOfRangeException(nameof(id), "Item ID must be zero or greater.");
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Item name cannot be empty.", nameof(name));
        if (image == null)
            throw new ArgumentNullException(nameof(image), "Item image cannot be null.");

        Id = id;
        Name = name;
        Description = description ?? string.Empty;
        Image = image;
    }

    public bool Equals(Item other)
    {
        return other != null && Id == other.Id && Name == other.Name &&
               Description == other.Description && Image == other.Image;
    }

    public override bool Equals(object obj)
    {
        return Equals(obj as Item);
    }

    public override int GetHashCode()
    {
        // .NETによると等しいItemは同じハッシュ値を返すべきなので、適当なハッシュ生成。
        unchecked
        {
            int hash = Id;
            hash = (hash * 397) ^ Name.GetHashCode();
            hash = (hash * 397) ^ Description.GetHashCode();
            hash = (hash * 397) ^ Image.GetHashCode();
            return hash;
        }
    }
}
