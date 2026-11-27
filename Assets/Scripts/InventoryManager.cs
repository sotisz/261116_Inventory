using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

// 드래그를 띄웠을때 

public sealed class InventoryManager : MonoBehaviour
{
    public static InventoryManager _inst { get; private set; }

    public GameObject _inventorySlotsParent;
    public GameObject _hotBarParent;
    public DraggingItem _draggingItem;
    public GameObject _container;

    public Item_SO _testItem1;
    public Item_SO _testItem2;

    private List<Slot> _inventorySlots = new();
    private List<Slot> _hotBarSlots = new();
    private List<Slot> _allSlots = new();
    public List<Slot> _AllSlots => _allSlots;

    private Slot _draggedSlot = null;
    private bool _isDragging = false;

    [Header("핫바에서 선택된 슬롯의 인덱스")] private int _selectedHotbarIdx = 0;
    [Header("핫바에서 선택된 슬롯의 불투명도")] public float _selectedOpacity = 0.9f;
    [Header("일반 아이템 슬롯의 불투명도")] public float _normalOpacity = 0.6f;

    [Header("오른손 트랜스폼")] public Transform _r_Hand;

    private GameObject _current_HandItem;

    [Header("아이템 제작")] public List<Recipe> _allRecipes = new();
    public Transform _craftingGrid;
    public GameObject _craftingBttnPrefab;

    public GameObject _recipeUIPrefab;

    public Transform _chestUI;
    List<Slot> _chestSlots = new();

    public GameObject _craftingMenu;
    
    
    // 핸들 이벤트(번외)
    public Action OnEndDrag;

    // 인벤토리 내용이 바뀔 때마다 발행
    public event Action OnInventoryChanged;

    public int Get_ItemCount(Item_SO item)
    {
        var total = 0;
        foreach (var slot in _allSlots)
            if (slot.Has_Item() && slot._HeldedItem == item)
                total += slot._ItemAmount;
        return total;
    }

    public bool Has_Item(Item_SO item, int amount)
    {
        return Get_ItemCount(item) >= amount;
    }

    public bool Remove_Item(Item_SO item, int amount)
    {
        if (!Has_Item(item, amount)) return false;

        var remaining = amount;
        foreach (var slot in _allSlots)
        {
            if (!slot.Has_Item() || slot._HeldedItem != item) continue;

            var take = Mathf.Min(slot._ItemAmount, remaining);
            slot.Set_Item(item, slot._ItemAmount - take);
            if (slot._ItemAmount <= 0) slot.ClearSlot();

            remaining -= take;
            if (remaining <= 0) break;
        }

        OnInventoryChanged?.Invoke();
        return true;
    }

    private void Awake()
    {
        _inst = this;

        _inventorySlots.AddRange(_inventorySlotsParent.GetComponentsInChildren<Slot>());
        _hotBarSlots.AddRange(_hotBarParent.GetComponentsInChildren<Slot>());

        _allSlots.AddRange(_inventorySlots);
        _allSlots.AddRange(_hotBarSlots);

        _draggingItem.Set_Info(false, null, 0);

        Toggle_Inventory();
        _container.SetActive(false);

        OnEndDrag += () => Handle_EquipHandItem();
        
        _chestUI.gameObject.SetActive(false);
        // 위에서 _chestUI를 비활성화했으므로 비활성 자식까지 포함(true)해야 슬롯이 수집됨
        _chestSlots.AddRange(_chestUI.GetComponentsInChildren<Slot>(true));
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F3))
            Add_Item(_testItem1, 3);

        if (Input.GetKeyDown(KeyCode.F4))
            Add_Item(_testItem2, 3);

        Start_Drag();
        Update_DragItemPosition();
        End_Drag();

        // 상자가 열려 있으면 Tab/Esc로 상자를 닫고, 아니면 Tab으로 인벤토리 토글
        var openedChest = Storage_Chest._Current;
        if (openedChest != null)
        {
            if (Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.Escape))
                openedChest.Close_Chest();
        }
        else if (Input.GetKeyDown(KeyCode.Tab))
            Toggle_Inventory();

        Handled_HotbarSelection();
        Handled_DropEquippedItem();
        Update_HotbarOpacity();

    }

    public void Add_Item(Item_SO itemToAdd, int amount)
    {
        var remain = Fill_Slots(itemToAdd, amount);

        if (remain > 0) Debug.Log("슬롯이 다 찼음..");

        OnInventoryChanged?.Invoke();
    }

    private int Fill_Slots(Item_SO itemToAdd, int amount)
    {
        var remainAmount = amount;

        // 1) 같은 아이템이 있는 슬롯에 먼저 채우기
        foreach (var slot in _allSlots)
            if (slot.Has_Item() && slot._HeldedItem == itemToAdd)
            {
                var currentAmount = slot._ItemAmount;
                var maxStack = itemToAdd._maxStackSize;

                if (currentAmount < maxStack)
                {
                    var spaceLeft = maxStack - currentAmount;
                    var amountToAdd = Mathf.Min(spaceLeft, remainAmount);

                    slot.Set_Item(itemToAdd, currentAmount + amountToAdd);

                    remainAmount -= amountToAdd;

                    if (remainAmount <= 0) return 0; // 다 넣었으면 남은 개수 0
                }
            }

        // 2) 빈 슬롯에 채우기
        foreach (var slot in _allSlots)
            if (!slot.Has_Item())
            {
                var amountToPlace = Mathf.Min(itemToAdd._maxStackSize, remainAmount);
                slot.Set_Item(itemToAdd, amountToPlace);

                remainAmount -= amountToPlace;

                if (remainAmount <= 0) return 0;
            }

        return remainAmount; // 못 넣고 남은 개수
    }

    private void Start_Drag()
    {
        if (Input.GetMouseButtonDown(0))
        {
            var hoveredSlot = Find_HoveredSlot();

            if (hoveredSlot != null && hoveredSlot.Has_Item())
            {
                _draggedSlot = hoveredSlot;
                _isDragging = true;

                _draggingItem.Set_Info(true, hoveredSlot._HeldedItem._icon, hoveredSlot._ItemAmount);
            }
        }
    }

    private void End_Drag()
    {
        if (Input.GetMouseButtonUp(0) && _isDragging)
        {
            var hoveredSlot = Find_HoveredSlot();

            if (hoveredSlot != null)
                HandleDrop(_draggedSlot, hoveredSlot);

            _draggingItem.Set_Info(false, null, 0);
            _draggedSlot = null;
            _isDragging = false;

            // Handle_EquipHandItem();

            OnEndDrag?.Invoke(); // 이벤트 발행
        }
    }

    private void HandleDrop(Slot from, Slot to)
    {
        if (from == to) return;

        if (!to.Has_Item())
        {
            to.Set_Item(from._HeldedItem, from._ItemAmount);
            from.ClearSlot();
            return;
        }

        if (to._HeldedItem == from._HeldedItem)
        {
            var space = to._HeldedItem._maxStackSize - to._ItemAmount;

            if (space > 0)
            {
                var move = Mathf.Min(space, from._ItemAmount);

                to.Set_Item(to._HeldedItem, to._ItemAmount + move);
                from.Set_Item(from._HeldedItem, from._ItemAmount - move);

                if (from._IsEmpty)
                    from.ClearSlot();

                return;
            }
        }

        var tempItem = to._HeldedItem;
        var tempAmount = to._ItemAmount;

        to.Set_Item(from._HeldedItem, from._ItemAmount);
        from.Set_Item(tempItem, tempAmount);
    }

    public Slot Find_HoveredSlot()
    {
        foreach (var slot in _allSlots)
            if (slot._isHovering)
                return slot;

        foreach (Slot slot in _chestSlots)
        {
            if (slot._isHovering)
                return slot;
        }
        return null;
    }

    private void Update_DragItemPosition()
    {
        if (_isDragging)
            _draggingItem.transform.position = Input.mousePosition;
    }

    public bool Is_open()
    {
        return _container.activeInHierarchy;
    }

    public void Toggle_Inventory()
    {
        _container.SetActive(!_container.activeInHierarchy);
        Cursor.lockState = Cursor.lockState == CursorLockMode.Locked ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = !Cursor.visible;
        _craftingMenu.SetActive(false);
    }


    private void Handled_HotbarSelection()
    {
        for (var i = 0; i < _hotBarSlots.Count; i++)
            if (Input.GetKeyDown((i + 1).ToString()))
            {
                _selectedHotbarIdx = i;
                Update_HotbarOpacity();
                Handle_EquipHandItem();
            }
    }

    private void Handled_DropEquippedItem()
    {
        if (!Input.GetKeyDown(KeyCode.Q)) return;

        var equippedSlot = _hotBarSlots[_selectedHotbarIdx];

        if (!equippedSlot.Has_Item()) return;

        var itemSO = equippedSlot._HeldedItem;
        var prefab = itemSO._itemPrefab;

        if (prefab == null) return;

        var dropped = Instantiate(prefab, Camera.main.transform.position + Camera.main.transform.forward,
            Quaternion.identity);

        var item = dropped.GetComponent<Item>();
        item._item = itemSO;
        item._amount = equippedSlot._ItemAmount;
        
        equippedSlot.ClearSlot();

        Handle_EquipHandItem();
        OnInventoryChanged?.Invoke();
    }

    private void Update_HotbarOpacity()
    {
        for (var i = 0; i < _hotBarSlots.Count; ++i)
        {
            var icon = _hotBarSlots[i].GetComponent<Image>();

            if (icon != null)
                icon.color = i == _selectedHotbarIdx
                    ? new Color(1, 1, 1, _selectedOpacity)
                    : new Color(1, 1, 1, _normalOpacity);
        }
    }

    public void Handle_EquipHandItem()
    {
        if (_current_HandItem != null) Destroy(_current_HandItem);

        var selectedSlot = _hotBarSlots[_selectedHotbarIdx];

        if (!selectedSlot.Has_Item()) return;

        var item = selectedSlot._HeldedItem;

        if (item._handItemPrefab == null) return;

        _current_HandItem = Instantiate(item._handItemPrefab, _r_Hand);
        _current_HandItem.transform.localPosition = Vector3.zero;
        _current_HandItem.transform.localRotation = Quaternion.identity;
        _current_HandItem.transform.localScale *= 1.5f;
    }

    private void Populate_CraftingGrid()
    {
        for (var i = _craftingGrid.childCount - 1; i >= 0; --i)
            Destroy(_craftingGrid.GetChild(i).gameObject);

        foreach (var recipe in _allRecipes)
        {
            var bttnObj = Instantiate(_craftingBttnPrefab, _craftingGrid);

            var img = bttnObj.transform.GetChild(0).GetComponent<Image>();
            img.sprite = recipe._result._icon;

            // 제작 후 생성되는 아이템의 갯수 표시
            var countText = bttnObj.transform.GetChild(1).GetComponent<TextMeshProUGUI>();
            countText.text = "x" + recipe._resultAmount;


            var bttn = bttnObj.GetComponent<Button>();
            bttn.interactable = Can_Craft(recipe);
            bttn.onClick.RemoveAllListeners();
            bttn.onClick.AddListener(() => Craft(recipe));

            foreach (var ingredient in recipe._ingredients)
            {
                var recipeUIIcon = Instantiate(_recipeUIPrefab, bttn.transform.GetChild(2));
                recipeUIIcon.GetComponent<Image>().sprite = ingredient._itemSO._icon;
                recipeUIIcon.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text =
                    "x" + ingredient._amount.ToString();
            }
        }
    }

    public void Craft(Recipe recipe)
    {
        if (!Can_Craft(recipe)) return;

        Consume_Ingredients(recipe);

        Add_Item(recipe._result, recipe._resultAmount);

        Populate_CraftingGrid();
    }

    private void Consume_Ingredients(Recipe recipe)
    {
        foreach (var ingredient in recipe._ingredients)
        {
            var remaining = ingredient._amount;

            foreach (var slot in _allSlots)
            {
                if (!slot.Has_Item()) continue;

                if ((Item_SO)slot._HeldedItem != ingredient._itemSO) continue;

                var take = Mathf.Min(slot._ItemAmount, remaining);

                slot.Set_Item(slot._HeldedItem, slot._ItemAmount - take);

                if (slot._ItemAmount <= 0)
                    slot.ClearSlot();

                remaining -= take;

                if (remaining <= 0) break;
            }
        }
    }

    public bool Can_Craft(Recipe recipe)
    {
        foreach (var ingredient in recipe._ingredients)
        {
            var totalFound = 0;

            foreach (var slot in _allSlots)
                if (slot.Has_Item() &&
                    (Item_SO)slot._HeldedItem == ingredient._itemSO)
                    totalFound += slot._ItemAmount;
            if (totalFound < ingredient._amount)
                return false;
        }

        return true;
    }

    public void Consume_EquippedItem(int amount = 1)
    {
        var equippedSlot = _hotBarSlots[_selectedHotbarIdx];
        if (!equippedSlot.Has_Item()) return;
        if (Is_open()) return;

        var newAmount = equippedSlot._ItemAmount - amount;

        if (newAmount <= 0)
            equippedSlot.ClearSlot();
        else
            equippedSlot.Set_Item(equippedSlot._HeldedItem, newAmount);
        
        
        Handle_EquipHandItem();
        OnInventoryChanged?.Invoke();
    }
    
}