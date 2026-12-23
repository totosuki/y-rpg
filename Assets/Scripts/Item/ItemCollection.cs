using System.Collections.Generic;

/// <summary>
/// Aggregate root for the player's collected items.
/// </summary>
public sealed class ItemCollection
{
    // 取得済みアイテムのIDを重複なく保持する。保存時にIDごとのビット列へ変換する。
    private readonly HashSet<int> collectedItemIds;

    public ItemCollection()
    {
        collectedItemIds = new HashSet<int>();
    }

    private ItemCollection(IEnumerable<int> itemIds)
    {
        collectedItemIds = new HashSet<int>();
        foreach (int itemId in itemIds)
        {
            if (itemId >= 0)
                collectedItemIds.Add(itemId);
        }
    }

    public bool Collect(Item item)
    {
        if (item == null || item.Id < 0)
            return false;

        return collectedItemIds.Add(item.Id);
    }

    public bool Contains(int itemId)
    {
        return itemId >= 0 && collectedItemIds.Contains(itemId);
    }

    public IReadOnlyCollection<int> CollectedItemIds
    {
        get { return new List<int>(collectedItemIds).AsReadOnly(); }
    }

    public static ItemCollection Restore(IEnumerable<int> itemIds)
    {
        return new ItemCollection(itemIds ?? new int[0]);
    }
}
