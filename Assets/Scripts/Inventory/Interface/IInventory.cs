using UnityEngine;

public enum ItemDataType
{
    Pack,
    Card,
    Currency,
}

public interface IInventory
{
    public void AddItem(ItemData itemData);
    public bool TryRemoveItem(ItemData itemData);
    public InventoryData GetAllItem(ItemDataType itemDataType);

    public int GetItemCount(ItemData itemDataType);
}
