using System;
using DG.Tweening;
using Project.CardSystem;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace Project.PackSystem
{
    public sealed class CardPackView : CardView, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Image _cardBackImage;
        [SerializeField] private Image _cardMainPart;
        [SerializeField] private Image _blinkImage;

        private Tween _flipTween;
        private bool _isCardSwap;

        public event Action<CardPackView> OnCardOpen;

        public override void SetData(CardData cardData)
        {
            base.SetData(cardData);
            SetColor(cardData.Rare);
            _isCardSwap = false;
            SetCardFace();
        }

        public void SetRayCastTarget(bool isCast)
        {
            _cardMainPart.raycastTarget = isCast;
        }

        private void SetCardFace()
        {
            _cardImage.gameObject.SetActive(_isCardSwap);
            _cardName.gameObject.SetActive(_isCardSwap);
            _cardBackImage.gameObject.SetActive(!_isCardSwap);
            _cardRareImage.gameObject.SetActive(_isCardSwap);
        }

        private void FlipCard()
        {
            _flipTween?.Kill();

            var sequence = DOTween.Sequence();

            sequence.Append(transform.DORotate(new Vector3(0, 90, 0), 0.5f).OnComplete(SetCardFace));
            sequence.Append(transform.DORotate(new Vector3(0, 0, 0), 0.5f)).OnComplete(() => OnCardOpen?.Invoke(this));

            _flipTween = sequence;
        }

        private void SetColor(CardRare rare)
        {
            switch (rare)
            {
                case CardRare.Normal:
                    _blinkImage.color = new Color(0, 0, 0, 0);
                    break;
                case CardRare.Rare:
                    _blinkImage.color = Color.blue;
                    break;
                case CardRare.Epic:
                    _blinkImage.color = Color.violet;
                    break;
                case CardRare.Legendary:
                    _blinkImage.color = Color.orange;
                    break;
            }
        }

        protected override void ResetView()
        {
            base.ResetView();
            _isCardSwap = false;
            _blinkImage.enabled = false;
            _blinkImage.color = Color.clear;
            
            _flipTween?.Kill();
            transform.rotation = Quaternion.identity;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_isCardSwap)
            {
                FlipCard();
                _isCardSwap = true;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!_isCardSwap && _cardMainPart.raycastTarget) _blinkImage.enabled = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!_isCardSwap && _cardMainPart.raycastTarget) _blinkImage.enabled = false;
        }

        public new class Factory : PlaceholderFactory<CardData, CardPackView>
        {
        }

        public new class Pool : MonoMemoryPool<CardPackView>
        {
            protected override void OnDespawned(CardPackView item)
            {
                item.ResetView();
                base.OnDespawned(item);
            }
        }
    }
}