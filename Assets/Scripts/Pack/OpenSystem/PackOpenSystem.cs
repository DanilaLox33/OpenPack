using System.Collections.Generic;
using System.Linq;
using Project.CardSystem;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace Project.PackSystem
{
    public class PackOpenSystem : MonoBehaviour, IDropHandler
    {
        [Inject] private PackController _packController;
        [Inject] private CardPackView.Pool _cardPool;
        
        [Inject] private IInventory _inventory;

        [SerializeField] private Button _button;
        [SerializeField] private Image _packImage;
        [SerializeField] private List<Transform> cardPos = new();

        private CardOpenMove _currentMove;

        private readonly List<CardPackView> _despawnObject = new();

        private int _packToComplete;

        [SerializeField] private float _timeMoveCard = 1.5f;

        private void Awake()
        {
            _currentMove = new StandardMove(cardPos.Select(s => s.position).ToList(), _timeMoveCard);
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(Close);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(Close);
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (eventData.pointerDrag.TryGetComponent<PackView>(out var pack))
            {
                pack.transform.localPosition = Vector3.zero;
                var data = _packController.GetCurrentPack();

                GetCards(data);
            }
        }

        private async void GetCards(PackData data)
        {
            _packImage.color = new Color(0, 0, 0, 0);
            var cards = new List<CardPackView>();

            foreach (var item in data.GetCards())
            {
                var card = _cardPool.Spawn();
                SetCardMove(card);
                card.SetRayCastTarget(false);
                card.SetData(item);
                cards.Add(card);
                card.OnCardOpen += CheckOpen;
                _inventory.AddItem(item);
                _packToComplete++;
            }

            await Awaitable.WaitForSecondsAsync(_currentMove.TimeToMove);
            
            foreach (var card in cards) card.SetRayCastTarget(true);
        }

        private void SetCardMove(CardPackView card)
        {
            card.transform.localPosition = Vector3.zero;
            _currentMove.CardMove(card.transform);
        }

        private void CheckOpen(CardPackView cardPackView)
        {
            _packToComplete--;
            cardPackView.OnCardOpen -= CheckOpen;
            _despawnObject.Add(cardPackView);

            if (_packToComplete > 0) return;

            _button.gameObject.SetActive(true);
        }

        private void Close()
        {
            foreach (var despawn in _despawnObject) _cardPool.Despawn(despawn);
            
            _packImage.color = new Color(1, 1, 1, 1);
            _button.gameObject.SetActive(false);
            _despawnObject.Clear();
        }
    }
}