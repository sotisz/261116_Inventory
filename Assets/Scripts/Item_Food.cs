using UnityEngine;

public class Item_Food : MonoBehaviour
{
    public int _hpIncrease = 1;

    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            InventoryManager inventory = InventoryManager._inst;
            inventory.Consume_EquippedItem();
            PlayerHealth._Inst.AddHealth(_hpIncrease);
        }
    }
}