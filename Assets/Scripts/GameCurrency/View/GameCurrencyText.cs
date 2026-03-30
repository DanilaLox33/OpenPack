using TMPro;
using UnityEngine;
using Zenject;

public class GameCurrencyText : MonoBehaviour
{
    private GameCurrency _currency;
    [SerializeField] private TextMeshProUGUI _currencyText;

    [Inject]
    public void Constructor(GameCurrency currency)
    {
        _currency = currency;
        _currencyText.text = _currency.Count.ToString();
    }

    private void SetText(int obj)
    {
        _currencyText.text = obj.ToString();
    }

    private void OnEnable()
    {
        _currency.OnCurrencyChange += SetText;
    }

    private void OnDisable()
    {
        _currency.OnCurrencyChange -= SetText;
    }
}