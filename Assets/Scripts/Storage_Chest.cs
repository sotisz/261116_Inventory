//==============================================================================
using System;
using UnityEngine;
//==============================================================================
//  상자 슬롯 하나의 정보..
[Serializable]
public class CChest_Item
{
    //  아이템 정보..
    public Item_SO _itemSO;

    //  아이템 갯수..
    public int _amount;

}// public class CChest_Item
//==============================================================================
//  플레이어와 상호작용( Interact )하기 위해 IInteractable를 구현..
public class Storage_Chest : MonoBehaviour, IInteractable
{
    //------------------------------
    //  상자가 관리할 수 있는 슬롯 갯수..
    public int _chestSize = 15;

    //  상자에 저장된 아이템 리스트..
    //  -   UI가 닫혀 있는 동안의 "실제 데이터"는 여기에 보관..
    public CChest_Item[] _storedItems;

    //  인벤토리의 상자 그리드 UI..
    static GameObject _chestUI;
    //  인벤토리의 상자 그리드의 자식으로 설정된 슬롯들..
    static Slot[] _slots;

    //  현재 이 상자가 열려 있는지 여부..
    bool _isOpen;

    //  현재 열려 있는 상자 (없으면 null)..
    public static Storage_Chest _Current { get; private set; }
    //------------------------------
    private void Awake()
    {
        //  슬롯 갯수만큼 배열을 만들고, 각 칸에 빈 CChest_Item을 채워 null 참조를 방지..
        _storedItems = new CChest_Item[_chestSize];

        for (int i = 0; i < _chestSize; ++i)
            _storedItems[i] = new();

    }// private void Awake()
    //------------------------------
    //  InventoryManager._inst는 모든 Awake가 끝난 뒤에 안전하므로 Start에서 UI를 참조..
    private void Start()
    {
        //  상자 UI가 참조된 정보가 없다면...
        if (_chestUI == null)
        {
            //  인벤토리에서 상자 UI 참조..
            InventoryManager inventory = InventoryManager._inst;
            _chestUI = inventory._chestUI.gameObject;

            //  true = 비활성화된 자식까지 포함해서
            //  자식 오브젝트들의 슬롯을 전부 참조..
            _slots = _chestUI.GetComponentsInChildren<Slot>(true);

            //  상자 UI off..
            _chestUI.SetActive(false);
        }

    }// private void Start()
    //------------------------------
    //  IInteractable 구현 : 상호작용 버튼을 누르면 토글..
    public void Interact()
    {
        if (!_isOpen) Open_Chest();
        else Close_Chest();
    }
    //------------------------------
    //  상자 열기..
    //  -   인벤토리를 함께 열고, 저장된 데이터를 UI 슬롯에 표시..
    private void Open_Chest()
    {
        //  인벤토리가 열려 있지 않다면 인벤토리 열기..
        //  -   상자 <-> 인벤토리 간 아이템 이동이 가능하도록 같이 열어둠..
        InventoryManager inventory = InventoryManager._inst;
        if (inventory.Is_open() is false)
            inventory.Toggle_Inventory();

        //  상자 UI 열기..
        _chestUI.SetActive(true);
        _isOpen = true;
        _Current = this;

        //  저장된 데이터(_storedItems)를 공유 UI 슬롯에 복원..
        for (int i = 0; i < _slots.Length; ++i)
        {
            CChest_Item data = _storedItems[i];

            if (data._itemSO != null)
                _slots[i].Set_Item(data._itemSO, data._amount);   //  아이템이 있으면 표시..
            else
                _slots[i].ClearSlot();                            //  없으면 슬롯 비우기..

        }// for (int i = 0; i < _slots.Length; ++i)

    }// private void Open_Chest()
    //------------------------------
    //  상자 닫기..
    //  -   UI 슬롯의 현재 상태를 _storedItems에 저장한 뒤 UI를 숨김..
    public void Close_Chest()
    {
        //  열려 있지 않으면 아무것도 하지 않음..
        if (!_isOpen) return;

        //  함께 열렸던 인벤토리도 닫기..
        InventoryManager inventory = InventoryManager._inst;
        inventory.Toggle_Inventory();

        _isOpen = false;
        if (_Current == this) _Current = null;

        //  플레이어가 UI에서 옮기고 바꾼 결과를 읽어와 데이터로 저장..
        for (int i = 0; i < _slots.Length; ++i)
        {
            if (_slots[i].Has_Item())
            {
                _storedItems[i]._itemSO = _slots[i]._HeldedItem;
                _storedItems[i]._amount = _slots[i]._ItemAmount;
            }
            else
            {
                //  빈 슬롯은 데이터도 초기화..
                _storedItems[i]._itemSO = null;
                _storedItems[i]._amount = 0;
            }

        }// for( int i = 0; i < _slots.Length; ++i )

        _chestUI.SetActive(false);

    }// public void Close_Chest()
    //------------------------------


}//	public class Storage_Chest : MonoBehaviour
 //==============================================================================