using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CraftingManager : MonoBehaviour
{
    [Header("아이템 제작")] [SerializeField] private List<Recipe> _allRecipes = new();
    [SerializeField] private Transform _craftingGrid;
    [SerializeField] private GameObject _craftingBttnPrefab;

    private readonly List<(Recipe recipe, Button bttn)> _buttons = new();

    [SerializeField] private GameObject _recipeUIPrefab;
    
    private void Start()
    {
        Build_Buttons();
        InventoryManager._inst.OnInventoryChanged += Refresh_Buttons;
        Refresh_Buttons();
    }

    private void OnDestroy()
    {
        if (InventoryManager._inst != null)
            InventoryManager._inst.OnInventoryChanged -= Refresh_Buttons;
    }

    // 버튼은 한 번만 만든다
    private void Build_Buttons()
    {
        foreach (var recipe in _allRecipes)
        {
            var bttnObj = Instantiate(_craftingBttnPrefab, _craftingGrid);

            // 제작 결과 아이콘
            bttnObj.transform.GetChild(0).GetComponent<Image>().sprite = recipe._result._icon;

            // 제작 결과 개수
            var countText = bttnObj.transform.GetChild(1).GetComponent<TextMeshProUGUI>();
            countText.text = "x" + recipe._resultAmount;

            // 필요한 재료 아이콘 및 개수
            foreach (var ingredient in recipe._ingredients)
            {
                var recipeUIIcon = Instantiate(_recipeUIPrefab, bttnObj.transform.GetChild(2));

                recipeUIIcon.GetComponent<Image>().sprite = ingredient._itemSO._icon;

                recipeUIIcon.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text =
                    "x" + ingredient._amount;
            }

            var bttn = bttnObj.GetComponent<Button>();
            var r = recipe; // 람다 캡처용

            bttn.onClick.AddListener(() => Craft(r));

            _buttons.Add((recipe, bttn));
        }
    }

    // 상태(interactable)만 갱신한다
    private void Refresh_Buttons()
    {
        foreach (var (recipe, bttn) in _buttons)
            bttn.interactable = Can_Craft(recipe);
    }

    public bool Can_Craft(Recipe recipe)
    {
        foreach (var ingredient in recipe._ingredients)
            if (!InventoryManager._inst.Has_Item(ingredient._itemSO, ingredient._amount))
                return false;
        return true;
    }

    public void Craft(Recipe recipe)
    {
        if (!Can_Craft(recipe)) return;

        foreach (var ingredient in recipe._ingredients)
            InventoryManager._inst.Remove_Item(ingredient._itemSO, ingredient._amount);

        InventoryManager._inst.Add_Item(recipe._result, recipe._resultAmount);
    }
}