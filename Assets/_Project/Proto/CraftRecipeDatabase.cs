using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CraftRecipeDatabase", menuName = "Proto/Craft Recipe Database")]
public class CraftRecipeDatabase : ScriptableObject
{
    [Serializable]
    public class Recipe
    {
        public ItemData inputA;
        public ItemData inputB;
        public ItemData output;
    }

    [SerializeField] private List<Recipe> recipes = new();
    public IReadOnlyList<Recipe> Recipes => recipes;

    public bool TryFindRecipe(ItemData a, ItemData b, out Recipe recipe)
    {
        recipe = null;
        if (a == null || b == null) return false;
        foreach (var r in recipes)
        {
            if (r == null || r.output == null || r.inputA == null || r.inputB == null) continue;
            bool direct = r.inputA == a && r.inputB == b;
            bool reverse = r.inputA == b && r.inputB == a;
            if (direct || reverse) { recipe = r; return true; }
        }
        return false;
    }
}
