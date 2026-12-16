using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class SingleShopItem : MonoBehaviour
{
    [SerializeField] TMP_Text cost;
    [SerializeField] TMP_Text description;
    [SerializeField, FormerlySerializedAs("name")] TMP_Text nameText;
    [SerializeField] Image image;
    [SerializeField] Button imageClickable;

    SingleItem item;
    ShopManager shopManager;

    void Awake()
    {
        shopManager = FindAnyObjectByType<ShopManager>();
        imageClickable.onClick.AddListener(Purchased);
    }

    void OnDestroy()
    {
        imageClickable.onClick.RemoveListener(Purchased);
    }

    public void SetUp(SingleItem startItem, int currentGoldValue)
    {
        if (startItem == null) return;
        this.item = startItem;        

        nameText.text = startItem.name;
        description.text = startItem.description;
        cost.text = startItem.price.ToString();
        image.sprite = LoadSprite(startItem.id);

        bool canAfford = currentGoldValue >= startItem.price;
        imageClickable.interactable = canAfford;
        cost.color = canAfford ? Color.black : Color.red;
    }

    static Sprite LoadSprite(int id)
    {
        string path = "Items/item-" + id.ToString("000");   // "Items/startItem-xxx"
        Sprite s = Resources.Load<Sprite>(path);
        if (s == null) Debug.LogWarning("Sprite not found: " + path);
        return s;
    }

    public void Purchased()
    {
        if (item == null) return;
        if (shopManager == null)
        {
            Debug.LogWarning("ShopManager not found in the scene");
            return;
        }
        shopManager.BuyButton(item);
    }
}