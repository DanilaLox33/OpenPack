using UnityEngine;

namespace Project.CardSystem
{
    public enum CardRare
    {
        Normal = 0,
        Rare = 1,
        Epic = 2,
        Legendary = 3,
    }

    [CreateAssetMenu(fileName = "CardData", menuName = "ItemData/CardData")]
    public sealed class CardData : ItemData
    {
        public string CardName = string.Empty;
        public string CardDescription = string.Empty;
        public Sprite Sprite;
        public CardRare Rare = CardRare.Normal;

        public override ItemDataType Type => ItemDataType.Card;
    }
}