using System;
using DG.Tweening;
using Project.CardSystem;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Project.CardCollection
{
    public class CardDustSystem : MonoBehaviour
    {
        [Inject] private IInventory _inventory;
        [Inject] private CollectionController _collectionController;
        [Inject] private CollectionCardView.Pool _pool;
        [Inject] private GameCurrency _currency;
        
        [SerializeField] private GameObject _buttonGroupHolder;

        [SerializeField] private DustButton _dustButton;

        private CollectionCardView _cardView;
        private Tween _moveTween;
        private CardData _currentCardData;

        private void OnEnable()
        {
            _dustButton.OnButtonClick += DisenchantCard;
        }

        private void OnDisable()
        {
            _dustButton.OnButtonClick -= DisenchantCard;
            _moveTween?.Kill();
        }

        public void DisenchantCard()
        {
            if (!_inventory.TryRemoveItem(_currentCardData)) return;
            SetCardActivity(_inventory.GetItemCount(_currentCardData));
            _currency.Add(((int)_currentCardData.Rare+1) * 2);
        }

        private void GetCard(CardData data, Vector3 pos)
        {
            _moveTween?.Kill();
            _cardView = _pool.Spawn();
            _currentCardData = data;
            _cardView.transform.SetParent(transform);
            _cardView.SetData(data);
            _cardView.transform.position = pos;
            SetCardActivity(_inventory.GetItemCount(data));
            _moveTween=_cardView.transform.DOMove(transform.position, 0.5f).OnComplete(() => _buttonGroupHolder.SetActive(true));
        }

        private void SetCardActivity(int count)
        {
            _cardView.SetActivity(count);
            _dustButton.SetEnable(count);
        }

        public void Open(CardData data, Vector3 pos)
        {
            gameObject.SetActive(true);
            GetCard(data, pos);
        }

        public void ClosePanel()
        {
            _pool.Despawn(_cardView);
            _collectionController.UpdatePage();
            _cardView = null;
            _currentCardData = null;
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            _moveTween?.Kill();
        }
    }
}