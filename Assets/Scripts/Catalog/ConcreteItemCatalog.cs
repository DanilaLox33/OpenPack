using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ConcreteItemCatalog<TData> : ItemCatalog where TData : ItemData
{
    public List<TData> Data;

    public int CardCount => Data.Count;

    public bool TryGetItem(int id, out TData data)
    {
        if (id >= Data.Count)
        {
            data = default;
            return false;
        }

        data = GetItem(id);
        return true;
    }

    public TData GetItem(int id)
    {
        return Data.FirstOrDefault(item => item.ItemID == id);
    }

    public TData GetRandomItem()
    {
        return Data[Random.Range(0, Data.Count)];
    }

    public List<TData> GetItems(int count)
    {
        return Data.OrderBy(_ => Random.value).Take(count).ToList();
    }
}