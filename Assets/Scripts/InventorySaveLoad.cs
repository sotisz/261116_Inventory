using UnityEngine;
using System.IO;


public class InventorySaveLoad : MonoBehaviour
{
    private string _path;

    private void Awake()
    {
        _path  = Application.persistentDataPath + "/inventory.json";
    }

    public void Save_Inventory()
    {
        CInventory_SaveData saveData = new();

        InventoryManager inventory = InventoryManager._inst;
        var Slots = inventory._AllSlots;

        foreach (var slot in Slots)
        {
            CSlot_Data slotData = new();

            if (slot.Has_Item())
            {
                slotData._itemID = slot._HeldedItem._itemID;
                slotData._amount = slot._ItemAmount;
            }
            else
            {
                slotData._itemID = "";
                slotData._amount = 0;
            }
            saveData._slots.Add(slotData);
        }
        
        string json = JsonUtility.ToJson(saveData, true);
        
        File.WriteAllText(_path, json);
        Debug.Log("Save to : " + _path);
    }

    public void Load_Inventory()
    {
        if  (!File.Exists(_path))
        {
            Debug.Log("No inventory found");
            return;
        }
        string json = File.ReadAllText(_path);
        CInventory_SaveData data = JsonUtility.FromJson<CInventory_SaveData>(json);
        InventoryManager inventory = InventoryManager._inst;
        var slots = inventory._AllSlots;

        for (int i = 0; i < slots.Count; ++i)
        {
            if (i >= data._slots.Count) break;
            
            CSlot_Data slotData = data._slots[i];

            if (!string.IsNullOrEmpty(slotData._itemID))
            {
                Item_SO item = ItemDB._inst.GetItem(slotData._itemID);
                slots[i].Set_Item(item, slotData._amount);
            }
            else
            {
                slots[i].ClearSlot();
            }
        }
        
        Debug.Log("Inventory loaded");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.U))
            Save_Inventory();
        
        if (Input.GetKeyDown(KeyCode.I))
            Load_Inventory();
    }
}
