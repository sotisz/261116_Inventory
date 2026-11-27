using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/New Item")]
public class Item_SO : ScriptableObject
{
    [Header("아이템 ID")] public string _itemID;

    [Header("아이템 이름")] public string _itemName;

    [Header("아이콘 이미지")] public Sprite _icon;

    [Header("아이템 최대 적재량")] public int _maxStackSize;

    [Header("지상에 놓일 아이템 프리펩")] public GameObject _itemPrefab;

    [Header("장착할 아이템 프리펩")] public GameObject _handItemPrefab;

    [Header("아이템 설명")] public string _descript;
}