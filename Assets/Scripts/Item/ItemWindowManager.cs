using UnityEngine;
using UnityEngine.UI;

public class ItemWindowManager : MonoBehaviour
{
    [Header("アイテムパネル")]
    public GameObject itemPanel;

    [Header("アイコンにいるアイテムの名前")]
    public Text iconText;

    [Header("アイコンにいるアイテムの説明")]
    public Text iconDescription;

    [Header("アイコンにいるアイテムの画像")]
    public Image iconImage;
    private ItemCollectionService itemCollection;

    private void UpdateItemImage()
    {
        for (int i = 0; i < itemCollection.ItemCount; i++)
        {
            Item item = itemCollection.GetItem(i);
            if (item == null) continue;
            if (!itemCollection.HasCollected(i)) continue;
            Image itemImage = GameObject.Find("ItemImage" + (i+1)).GetComponent<Image>();
            itemImage.sprite = item.Image;
            itemImage.color = new Color(1, 1, 1, 1);
        }
    }

    private void UpdateIcon(int id)
    {
        Item item = itemCollection.GetItem(id);
        if (item == null) return;
        iconText.text = item.Name;
        iconDescription.text = item.Description;
        iconImage.sprite = item.Image;
        iconImage.color = new Color(1, 1, 1, 1);
    }

    public void OnClickWindowButton()
    {
        if (itemPanel.activeSelf == false)
        {
            itemPanel.SetActive(true);
            UpdateItemImage(); // アイテムウィンドウが開いたときにアイテムの画像を更新
        }
        else
        {
            itemPanel.SetActive(false);
        }
    }

    public void OnClickItemImage(int id)
    {
        if (id < 0 || id >= itemCollection.ItemCount) return;
        if (!itemCollection.HasCollected(id)) return;
        UpdateIcon(id);
    }

    private void Start()
    {
        itemCollection = GameObject.Find("Items").GetComponent<ItemCollectionService>();
    }
}
