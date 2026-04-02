using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace Project.Shop
{
    public class ShopItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Inject] protected IInventory inventory;
        [Inject] protected ShopItemPopup popup;
        [SerializeField] protected BuyButton buyButton;
        [SerializeField] protected TextMeshProUGUI itemNameText;
        protected string itemDescriptionText = string.Empty;
        [SerializeField] protected Image image;

        protected ItemData data;

        [Inject]
        public void Construct(ShopItemData itemData)
        {
            image.sprite = itemData.Icon;
            itemNameText.text = itemData.Name;
            itemDescriptionText = itemData.Description;
            data = itemData.ItemData;

            buyButton.SetCost(itemData.cost);
        }

        private void BuyItem()
        {
            inventory.AddItem(data);
        }

        private void OnEnable()
        {
            buyButton.OnButtonClick += BuyItem;
        }


        private void OnDisable()
        {
            buyButton.OnButtonClick -= BuyItem;
            popup.ClosePopup();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (popup != null)
            {
                popup.OpenPopup(transform.position, itemDescriptionText);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (popup != null)
            {
                popup.ClosePopup();
            }
        }

        public class Factory : PlaceholderFactory<ShopItemData, ShopItem>
        {
        }
    }
}