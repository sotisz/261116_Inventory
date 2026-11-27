using UnityEngine;

public class Item_Food : MonoBehaviour
{
    public int _hpIncrease = 1;

    private void Update()
    {
        if (!Input.GetMouseButtonDown(1)) return;

        // 손에 들고 있는 아이템(오른손 트랜스폼의 자식)만 먹기 동작을 함
        // - 지면에 놓인 아이템은 반응하지 않음
        if (!transform.IsChildOf(InventoryManager._inst._r_Hand)) return;

        // 실제로 아이템을 소모한 경우에만 체력 회복
        if (InventoryManager._inst.Consume_EquippedItem())
            PlayerHealth._Inst.AddHealth(_hpIncrease);
    }
}
