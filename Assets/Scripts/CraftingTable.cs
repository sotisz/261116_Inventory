using UnityEngine;

public class CraftingTable : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        InventoryManager inventory = InventoryManager._inst;
        inventory.Toggle_Inventory();
        
        if(inventory._craftingMenu.activeInHierarchy == false)
            inventory._craftingMenu.SetActive(true);
        else
            inventory._craftingMenu.SetActive(false);
    }
}
