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
        public string Name=string.Empty;
        public string Description=string.Empty;

        [Header("Item setting")] public ItemData ItemData;

        public int cost;
    }

    public class GameShop : MonoBehaviour
    {
        [Inject] private ShopItem.Factory _factory;

        [SerializeField] private List<ShopItemData> _items = new();

        private void Awake()
        {
            CreateItem();
        }

        private void CreateItem()
        {
            foreach (var item in _items)
            {
               _factory.Create(item);
            }
        }
    }
}