using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class InventoryItemData
{
    public int ID;
    public int Count;
}

[Serializable]
public class InventoryData
{
    [SerializeField] private List<InventoryItemData> _catalog = new();
    public event Action OnItemChange;

    public IReadOnlyList<InventoryItemData> Catalog => _catalog;

    public void AddItem(int id)
    {
        var item = _catalog.FirstOrDefault(i => i.ID == id);

        if (item != null)
            item.Count += 1;
        else
            _catalog.Add(new InventoryItemData { ID = id, Count = 1 });

        OnItemChange?.Invoke();
    }

    public int GetItemCount(int id)
    {
        var item = _catalog.FirstOrDefault(i => i.ID == id);
        return item?.Count ?? 0;
    }

    public bool TryRemoveItem(int id)
    {
        var item = _catalog.First(i => i.ID == id);

        if (item.Count <= 0) return false;

        item.Count -= 1;

        OnItemChange?.Invoke();

        return true;
    }
}