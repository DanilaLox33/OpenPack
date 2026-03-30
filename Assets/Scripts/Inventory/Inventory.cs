using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

[Serializable]
public class InventoryPart
{
    [SerializeField] public ItemDataType ItemType;
    [SerializeField] public InventoryData Catalog;
}

[Serializable]
public class Inventory : IInventory, IInitializable, IDisposable
{
    [Inject] private ISaveSystem _saveSystem;
    [SerializeField] private List<InventoryPart> data = new();

    public void Initialize()
    {
        var curData = _saveSystem.Load<Inventory>();
        data = curData != null ? curData.data : new List<InventoryPart>();
    }

    public void AddItem(ItemData itemData)
    {
        var inventoryData = data.FirstOrDefault(d => d.ItemType == itemData.Type);

        if (inventoryData == null)
        {
            inventoryData = new InventoryPart
            {
                ItemType = itemData.Type,
                Catalog = new InventoryData()
            };
            data.Add(inventoryData);
        }

        inventoryData.Catalog.AddItem(itemData.ItemID);
    }

    public InventoryData GetAllItem(ItemDataType itemDataType)
    {
        var inventoryData = data.FirstOrDefault(d => d.ItemType == itemDataType);

        if (inventoryData == null)
        {
            inventoryData = new InventoryPart
            {
                ItemType = itemDataType,
                Catalog = new InventoryData()
            };
            data.Add(inventoryData);
        }

        return inventoryData.Catalog;
    }

    public int GetItemCount(ItemData itemDataType)
    {
        var inventoryData = data.FirstOrDefault(d => d.ItemType == itemDataType.Type);
        return inventoryData != null ? inventoryData.Catalog.GetItemCount(itemDataType.ItemID) : 0;
    }


    public bool TryRemoveItem(ItemData itemData)
    {
        var inventoryData = data.FirstOrDefault(d => d.ItemType == itemData.Type);

        if (inventoryData == null) return false;

        return inventoryData.Catalog.TryRemoveItem(itemData.ItemID);
    }

    public void Dispose()
    {
        _saveSystem.Save(this);
    }
}