using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DraggingItem : MonoBehaviour
{
    [SerializeField] private Image _icon;

    [SerializeField] private TextMeshProUGUI _amount;

    public void Set_Info(bool isAct, Sprite icon, int amount)
    {
        gameObject.SetActive(isAct);
        _icon.sprite = icon;
        _amount.text = amount.ToString();
    }
}