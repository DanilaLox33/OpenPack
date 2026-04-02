using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Project.Shop
{
    public sealed class BuyButton : MonoBehaviour
    {
        [Inject] private GameCurrency _currency;

        [SerializeField] private Button _currentButton;
        [SerializeField] private TextMeshProUGUI _currentText;
        private int _currentCost=0;

        public event Action OnButtonClick;

        private void SetEnable(int obj)
        {
            _currentButton.enabled = _currentCost <= obj;
        }

        public void SetCost(int cost)
        {
            _currentCost = cost;
            _currentText.text = cost.ToString();
        }

        private void BuyItem()
        {
            OnButtonClick?.Invoke();
            _currency.TryRemove(_currentCost);
        }

        private void OnEnable()
        {
            _currentButton.onClick.AddListener(BuyItem);
            _currency.OnCurrencyChange += SetEnable;
        }

        private void OnDisable()
        {
            _currentButton.onClick.RemoveListener(BuyItem);
            _currency.OnCurrencyChange -= SetEnable;
        }
    }
}