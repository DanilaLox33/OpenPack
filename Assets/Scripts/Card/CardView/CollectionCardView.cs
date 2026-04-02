using Project.CardSystem;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

namespace Project.CardCollection
{
    public class CollectionCardView : CardView, IPointerClickHandler
    {
        [SerializeField] private TextMeshProUGUI _cardCount;
        [Inject] private CardDustSystem _cardDustSystem;
        private CardData _data;
        private int _count=0;

        public override void SetData(CardData cardData)
        {
            base.SetData(cardData);
            _data = cardData;
        }

        public void SetActivity(int count)
        {
            _count = count;
            _cardCount.text = _count.ToString();
            _cardImage.color = count > 0 ? Color.white : Color.gray;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            _cardDustSystem.Open(_data, transform.position);
        }

        public new class Factory : PlaceholderFactory<CardData, CollectionCardView>
        {
        }

        public new class Pool : MonoMemoryPool<CollectionCardView>
        {
            protected override void OnDespawned(CollectionCardView item)
            {
                item.ResetView();
                base.OnDespawned(item);
            }
        }
    }
}