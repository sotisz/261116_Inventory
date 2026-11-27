using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryDescriptionUI : MonoBehaviour
{
    [Header("아이템 설명 패널")] [SerializeField] private GameObject _itemDescParent;
    [SerializeField] private Image _itemDescIcon;
    [SerializeField] private TextMeshProUGUI _item_Name;
    [SerializeField] private TextMeshProUGUI _item_Desc;

    private void Update()
    {
        Update_ItemDesc();
    }

    public void Set_ItemInfoUI(Sprite icon, string name, string desc)
    {
        _itemDescIcon.sprite = icon;
        _item_Desc.text = desc;
        _item_Name.text = name;
    }

    private void Update_ItemDesc()
    {
        var hoveredSlot = InventoryManager._inst.Find_HoveredSlot();

        if (hoveredSlot != null)
        {
            var hoveredItem = hoveredSlot._HeldedItem;
            if (hoveredItem != null)
            {
                _itemDescParent.SetActive(true);
                Set_ItemInfoUI(hoveredItem._icon, hoveredItem._itemName, hoveredItem._descript);
                return;
            }
        }

        _itemDescParent.SetActive(false);
    }
}