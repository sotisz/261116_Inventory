using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class CSlot_Data
{
    public string _itemID;
    public int _amount;
}

[System.Serializable]
public class CInventory_SaveData
{
    public List<CSlot_Data> _slots = new();
}
public class ItemDB : MonoBehaviour
{
    public static ItemDB _inst{get; private set;}
    
    public List<Item_SO> _allItems;
    private Dictionary<string, Item_SO> _itemLookup = new();

    private void Awake()
    {
        _inst = this;
        
        foreach(var item in _allItems)
            _itemLookup[item._itemID] = item;
    }

    public Item_SO GetItem(string id)
    {
        return _itemLookup.TryGetValue(id, out var value) ? value : null;
    }





}
