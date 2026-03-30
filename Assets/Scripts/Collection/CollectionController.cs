using System;
using System.Collections.Generic;
using System.Linq;
using Project.CardSystem;
using Zenject;

namespace Project.CardCollection
{
    public class CollectionController : IInitializable
    {
        [Inject] private IInventory _inventory;
        [Inject] private CardCatalog _catalog;
        [Inject] private CollectionCardView.Pool _pool;

        private readonly int _cardToPage = 10;
        private readonly List<CollectionCardView> _cardViews = new();

        public int CurrentPage { get; private set; }

        public int LastPage
        {
            get
            {
                var page = _catalog.CardCount / _cardToPage;
                return page;
            }
        }

        public event Action<int> OnPageChange;

        private void LoadCard(CardData data)
        {
            var card = _pool.Spawn();
            card.SetData(data);

            card.transform.SetSiblingIndex(_cardViews.Count);

            card.SetActivity(_inventory.GetItemCount(data));
            _cardViews.Add(card);
        }

        private void CloseCard()
        {
            foreach (var card in _cardViews) _pool.Despawn(card);
            _cardViews.Clear();
        }

        private List<CardData> GetPageData(int page)
        {
            var data = new List<CardData>();

            for (var i = 0; i < _cardToPage; i++)
            {
                if (!_catalog.TryGetItem(page * _cardToPage + i, out var card)) break;

                data.Add(card);
            }

            return data.OrderBy(card => card.ItemID).ToList();
        }

        public void LoadPage(int page)
        {
            var pageData = GetPageData(page);

            if (pageData.Count < 1) return;

            CloseCard();

            foreach (var data in pageData) LoadCard(data);
            CurrentPage = page;

            OnPageChange?.Invoke(page);
        }

        public void UpdatePage()
        {
            LoadPage(CurrentPage);
        }

        public void Initialize()
        {
            LoadPage(0);
        }
    }
}