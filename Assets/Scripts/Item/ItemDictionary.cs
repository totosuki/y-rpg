using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Unity-authored item definitions and their presentation assets.
/// </summary>
[CreateAssetMenu(fileName = "ItemDictionary", menuName = "Game/Item Dictionary")]
public sealed class ItemDictionary : ScriptableObject
{
    [Serializable]
    private sealed class ItemData
    {
        [SerializeField] private int id;
        [SerializeField] private string itemName;
        [SerializeField, TextArea(3, 10)] private string description;
        [SerializeField] private Sprite image;

        public int Id => id;
        public Sprite Image => image;

        public Item ToItem()
        {
            return new Item(id, itemName, description, image);
        }
    }

    [SerializeField] private List<ItemData> items = new List<ItemData>();

    [NonSerialized] private Dictionary<int, ItemData> itemsById;

    public int Count => items == null ? 0 : items.Count;

    public bool TryGetItem(int id, out Item item)
    {
        EnsureLookup();
        if (itemsById.TryGetValue(id, out ItemData data))
        {
            item = data.ToItem();
            return true;
        }

        item = null;
        return false;
    }

    private void OnEnable()
    {
        RebuildLookup();
    }

    private void OnValidate()
    {
        RebuildLookup();
    }

    private void EnsureLookup()
    {
        if (itemsById == null)
            RebuildLookup();
    }

    private void RebuildLookup()
    {
        itemsById = new Dictionary<int, ItemData>();
        if (items == null)
            return;

        foreach (ItemData data in items)
        {
            if (data == null)
                continue;

            if (itemsById.ContainsKey(data.Id))
            {
                Debug.LogError($"Item ID {data.Id} is defined more than once.", this);
                continue;
            }

            try
            {
                Item item = data.ToItem();
                itemsById.Add(item.Id, data);
                if (data.Image == null)
                    Debug.LogError($"Item ID {item.Id} does not have an image assigned.", this);
            }
            catch (ArgumentException exception)
            {
                Debug.LogError($"Invalid item entry: {exception.Message}", this);
            }
        }
    }
}
