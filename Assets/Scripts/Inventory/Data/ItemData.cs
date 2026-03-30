using UnityEngine;

public abstract class ItemData : ScriptableObject
{
    public abstract ItemDataType Type { get; }
    public int ItemID=0;
}