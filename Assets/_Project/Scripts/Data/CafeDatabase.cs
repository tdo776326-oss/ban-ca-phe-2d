using System.Collections.Generic;
using UnityEngine;

namespace RainyCafe.Data
{
    /// <summary>
    /// Cơ sở dữ liệu trung tâm gom toàn bộ nguyên liệu, công thức, khách hàng và đồ trang trí.
    /// </summary>
    [CreateAssetMenu(fileName = "CafeDatabase", menuName = "Rainy Cafe/Cafe Database")]
    public class CafeDatabase : ScriptableObject
    {
        public List<IngredientData> ingredients = new List<IngredientData>();
        public List<RecipeData> recipes = new List<RecipeData>();
        public List<CustomerData> customers = new List<CustomerData>();
        public List<DecorationData> decorations = new List<DecorationData>();

        public RecipeData FindRecipe(IReadOnlyList<IngredientData> selected)
        {
            for (int i = 0; i < recipes.Count; i++)
            {
                var recipe = recipes[i];
                if (recipe != null && recipe.Matches(selected))
                    return recipe;
            }
            return null;
        }

        public IngredientData GetIngredientById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < ingredients.Count; i++)
            {
                if (ingredients[i] != null && ingredients[i].id == id)
                    return ingredients[i];
            }
            return null;
        }

        public RecipeData GetRecipeById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < recipes.Count; i++)
            {
                if (recipes[i] != null && recipes[i].id == id)
                    return recipes[i];
            }
            return null;
        }

        public DecorationData GetDecorationById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < decorations.Count; i++)
            {
                if (decorations[i] != null && decorations[i].id == id)
                    return decorations[i];
            }
            return null;
        }

        public CustomerData GetCustomerById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < customers.Count; i++)
            {
                if (customers[i] != null && customers[i].id == id)
                    return customers[i];
            }
            return null;
        }
    }
}
