using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Project.CardSystem
{
    public class CardView : MonoBehaviour
    {
        [SerializeField] protected Image _cardImage;
        [SerializeField] protected TextMeshProUGUI _cardName;
        [SerializeField] protected Image _cardRareImage;

        public virtual void SetData(CardData cardData)
        {
            _cardImage.sprite = cardData.Sprite;
            _cardName.text = cardData.CardName;
            _cardRareImage.color = GetRareColor(cardData.Rare);
        }

        protected virtual Color GetRareColor(CardRare cardRare)
        {
            return cardRare switch
            {
                CardRare.Normal => Color.white,
                CardRare.Rare => Color.blue,
                CardRare.Epic => Color.violet,
                CardRare.Legendary => Color.orange,
                _ => Color.white
            };
        }

        protected virtual void ResetView()
        {
            _cardImage.sprite = null;
            _cardName.text = string.Empty;
            _cardRareImage.color = Color.white;
        }

        public class Factory : PlaceholderFactory<CardData, CardView>
        {
        }

        public class Pool : MonoMemoryPool<CardView>
        {
        }
    }
}