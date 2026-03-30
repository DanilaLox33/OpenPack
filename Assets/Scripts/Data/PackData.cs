using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Project.CardSystem
{
    [CreateAssetMenu(fileName = "PackData", menuName = "ItemData/PackData")]
    public sealed class PackData : ItemData
    {
        public string PackName = string.Empty;
        public string PackDescription = string.Empty;
        public Sprite Sprite;

        [SerializeField] private int _itemPackCount = 5;

        [SerializeField] private CardCatalog cardCatalog;

        public override ItemDataType Type => ItemDataType.Pack;

        public List<CardData> GetCards(int count)
        {
            return cardCatalog.GetItems(count);
        }

        public List<CardData> GetCards()
        {
            return cardCatalog.GetItems(_itemPackCount);
        }
    }
}