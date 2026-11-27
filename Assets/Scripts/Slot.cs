using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class Slot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public bool _isHovering;

    public Image _iconImage;
    public TextMeshProUGUI _amountText;

    private Item_SO _heldedItem;
    public Item_SO _HeldedItem => _heldedItem;

    public void Set_Item(Item_SO item, int amount = 1)
    {
        _heldedItem = item;
        _itemAmount = amount;

        Update_SlotUI();
    }

    protected virtual void Update_SlotUI()
    {
        if (_heldedItem != null)
        {
            _iconImage.enabled = true;
            _iconImage.sprite = _heldedItem._icon;
            _amountText.text = _itemAmount.ToString();
        }
        else
        {
            _iconImage.enabled = false;
            _amountText.text = "";
        }
    }

    private int _itemAmount;

    public int _ItemAmount => _itemAmount;

    public bool _IsEmpty => _itemAmount <= 0;

    public int Remove_Amount(int amoutToRemove)
    {
        _itemAmount -= amoutToRemove;

        if (_itemAmount <= 0)
            ClearSlot();

        return _itemAmount;
    }

    public void ClearSlot()
    {
        _heldedItem = null;

        _itemAmount = 0;

        Update_SlotUI();
    }
    public bool Has_Item()
    {
        return _heldedItem != null;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isHovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isHovering = false;
    }

    // UI가 꺼질 때는 OnPointerExit가 호출되지 않아 호버 상태가 남으므로 직접 초기화
    private void OnDisable()
    {
        _isHovering = false;
    }
    
} 