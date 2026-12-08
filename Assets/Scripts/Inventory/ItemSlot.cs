using Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour
{
    [SerializeField] Image itemImage;
    [SerializeField] TextMeshProUGUI itemName;
    [SerializeField] TextMeshProUGUI itemQuantity;
    public ItemDefinition Item { get; private set; }
    [SerializeField] private int quantity;
    [SerializeField] private Sprite nullSprite;
    
    private Button slotButton;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        slotButton = GetComponent<Button>();
        slotButton.onClick.AddListener(HandleClick);
        if (Item == null)
        {
            HideItem();
        }
    }

    void HideItem()
    {
        itemImage.sprite = nullSprite;
        itemName.text = "";
        itemQuantity.text = "";
    }

    public void UpdateItem(ItemDefinition item, int quantityInInventory, int recipeCount = 0, bool showRecipeCount = true)
    {
        if (item == null)
        {
            HideItem();
            return;
        }
        
        this.quantity = quantityInInventory;
        if (itemName != null) itemName.text = item.DisplayName;
        if (itemQuantity != null)
        {
            if (showRecipeCount)
            {
                itemQuantity.text = $"{quantityInInventory}/{recipeCount}";
            }
            else
            {
                itemQuantity.text = $"{quantityInInventory}";
            }
        }

        if (itemImage != null)
        {
            if (item.Icon != null)
            {
                itemImage.sprite = item.Icon;
            }
            else
            {
                itemImage.sprite = nullSprite;
            }
        }
        
        
    }

    void HandleClick()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
