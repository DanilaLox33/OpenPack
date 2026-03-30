using System;
using UnityEngine;
using Zenject;

[Serializable]
public class GameCurrency : IInitializable, ILateDisposable
{
    [Inject] protected ISaveSystem saveSystem;
    [SerializeField] protected int currentCount;

    public int Count
    {
        get => currentCount;
        set
        {
            currentCount = value;
            OnCurrencyChange?.Invoke(value);
        }
    }

    public event Action<int> OnCurrencyChange;

    [Inject]
    public virtual void Initialize()
    {
        var data = saveSystem.Load<GameCurrency>();
        Count = data.Count;
    }

    public void Add(int cou)
    {
        Count += cou;
    }


    public bool TryRemove(int count)
    {
        if (count > Count) return false;
        Count -= count;
        return true;
    }

    public void LateDispose()
    {
        saveSystem?.Save(this);
    }
}