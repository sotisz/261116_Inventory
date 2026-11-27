using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class CIngredient
{
    public Item_SO _itemSO;

    public int _amount;
}

[CreateAssetMenu(fileName = "Recipe", menuName = "Scriptable Objects/Recipe")]
public class Recipe : ScriptableObject
{
    public List<CIngredient> _ingredients;

    public Item_SO _result;

    public int _resultAmount;
}