using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Project.Shop
{
    [Serializable]
    public class ShopItemData
    {
        public Sprite Icon;
        public string Name = string.Empty;
        public string Description = string.Empty;

        [Header("Item setting")]
        public ItemData ItemData;

        public int cost = 0;
    }

    public class GameShop : MonoBehaviour
    {
        [Inject] private ShopItem.Factory _factory;

        [SerializeField] private List<ShopItemData> _items = new();

        private List<ShopItem> _currentItems = new();

        private void Awake()
        {
            CreateItems();
        }

        private void CreateItems()
        {
            foreach (var item in _items)
            {
                if (item.ItemData == null)
                {
                    continue;
                }

                var shopItem = _factory.Create(item);
                _currentItems.Add(shopItem);
            }
        }

        private void OnDestroy()
        {
            foreach (var item in _currentItems)
            {
                if (item == null)
                {
                    continue;
                }
                Destroy(item);
            }
            _currentItems.Clear();
        }
    }
}