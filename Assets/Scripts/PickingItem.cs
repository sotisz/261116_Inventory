using UnityEngine;

public class PickingItem : MonoBehaviour
{
    [Header("아이템 줍기 범위")] public float _pickupRange = 5f;
    [Header("선택한 오브젝트 표시용 머터리얼")] public Material _highlightMaterial;

    private Material _originalMaterial;
    private Renderer _lookedAtRenderer;

    private void Update()
    {
        // 인벤토리가 열려 있으면 하이라이트를 풀고 줍기 동작은 하지 않음
        if (InventoryManager._inst.Is_open())
        {
            Clear_Highlight();
            return;
        }

        Detect_LookedAtItem();
        Pick_Up();
    }

    private void Clear_Highlight()
    {
        if (_lookedAtRenderer != null)
            _lookedAtRenderer.material = _originalMaterial;

        _lookedAtRenderer = null;
        _originalMaterial = null;
    }

    private void Detect_LookedAtItem()
    {
        Clear_Highlight();

        var ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        if (Physics.Raycast(ray, out var hitInfo, _pickupRange))
        {
            var item = hitInfo.collider.GetComponent<Item>();

            if (item != null && item.TryGetComponent<Renderer>(out var rend))
            {
                _originalMaterial = rend.material;
                rend.material = _highlightMaterial;
                _lookedAtRenderer = rend;
            }
        }
    }

    private void Pick_Up()
    {
        if (_lookedAtRenderer != null && Input.GetKeyDown(KeyCode.E))
            if (_lookedAtRenderer.TryGetComponent<Item>(out var item))
            {
                InventoryManager._inst.Add_Item(item._item, item._amount);
                Destroy(item.gameObject);

                _lookedAtRenderer = null;
                _originalMaterial = null;

                InventoryManager._inst.Handle_EquipHandItem();
            }
    }
}