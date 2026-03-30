using System;
using UnityEngine;
using UnityEngine.UI;

public abstract class GameButton : MonoBehaviour
{
    [SerializeField] protected Button currentButton;

    public event Action OnButtonClick;

    protected virtual void OnEnable()
    {
        currentButton.onClick.AddListener(ClickButton);
    }

    protected virtual void ClickButton()
    {
        OnButtonClick?.Invoke();
    }

    protected virtual void OnDisable()
    {
        currentButton.onClick.RemoveListener(ClickButton);
    }
}