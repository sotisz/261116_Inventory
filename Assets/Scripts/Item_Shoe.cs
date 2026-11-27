using UnityEngine;

// 손에 든 신발을 우클릭하면 1개 소모하고 일정 시간 동안 이동 속도가 증가한다.
// - 손용 프리팹(Item_Shoe(Hand))에 붙인다.
public class Item_Shoe : MonoBehaviour
{
    [Header("속도 배율")] public float _speedMultiplier = 1.5f;
    [Header("지속 시간(초)")] public float _duration = 5f;

    private void Update()
    {
        if (!Input.GetMouseButtonDown(1)) return;

        // 손에 들고 있는 아이템(오른손 트랜스폼의 자식)만 동작
        if (!transform.IsChildOf(InventoryManager._inst._r_Hand)) return;

        var player = GetComponentInParent<FPSCameraController>();
        if (player == null)
        {
            Debug.LogWarning("Item_Shoe : 부모에서 FPSCameraController를 찾지 못함");
            return;
        }

        // 실제로 아이템을 소모한 경우에만 효과 적용
        if (InventoryManager._inst.Consume_EquippedItem())
            player.Boost_Speed(_speedMultiplier, _duration);
    }
}
