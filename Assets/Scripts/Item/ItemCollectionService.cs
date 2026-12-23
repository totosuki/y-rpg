using UnityEngine;

/// <summary>
/// Unity composition and presentation adapter for the item collection use cases.
/// Domain state is held by ItemCollection; persistence is handled by PlayerPrefsItemRepository.
/// </summary>
public class ItemCollectionService : MonoBehaviour
{
    [SerializeField] private ItemDictionary itemDictionary;

    private PlayerPrefsItemRepository itemRepository;
    private ItemCollection itemCollection;

    private void Awake()
    {
        itemRepository = new PlayerPrefsItemRepository();
        itemCollection = itemRepository.Load();
    }

    public bool CollectItem(int itemId)
    {
        if (!itemDictionary.TryGetItem(itemId, out Item item))
        {
            Debug.LogError($"Item ID {itemId} is not defined.", this);
            return false;
        }

        if (!itemCollection.Collect(item))
            return false;

        itemRepository.Save(itemCollection);
        return true;
    }

    public bool HasCollected(int itemId)
    {
        return itemCollection.Contains(itemId);
    }

    public int ItemCount
    {
        get { return itemDictionary.Count; }
    }

    public Item GetItem(int id)
    {
        itemDictionary.TryGetItem(id, out Item item);
        return item;
    }

}
