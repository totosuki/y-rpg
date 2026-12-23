using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// PlayerPrefs-backed persistence for collected item IDs.
/// </summary>
public sealed class PlayerPrefsItemRepository
{
    private const string CollectionKey = "CollectItemBit";

    public ItemCollection Load()
    {
        // 保存された整数の各ビットを調べ、立っているビット位置をアイテムIDとして復元する。
        int bits = PlayerPrefs.GetInt(CollectionKey, 0);
        var itemIds = new List<int>();

        for (int itemId = 0; itemId < 32; itemId++)
        {
            if ((bits & (1 << itemId)) != 0)
                itemIds.Add(itemId);
        }

        return ItemCollection.Restore(itemIds);
    }

    public void Save(ItemCollection collection)
    {
        int bits = 0;
        foreach (int itemId in collection.CollectedItemIds)
        {
            // intの32ビットを使うため、保存できるIDは0〜31。ID 3なら3番目のビットを立てる。
            if (itemId >= 0 && itemId < 32)
                bits |= 1 << itemId;
        }

        PlayerPrefs.SetInt(CollectionKey, bits);
        PlayerPrefs.Save();
    }
}
