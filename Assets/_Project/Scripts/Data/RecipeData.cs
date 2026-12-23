using System.Collections.Generic;
using UnityEngine;

namespace RainyCafe.Data
{
    /// <summary>
    /// Định nghĩa một công thức đồ uống gồm 3 nguyên liệu, giá bán và mô tả.
    /// </summary>
    [CreateAssetMenu(fileName = "Recipe_", menuName = "Rainy Cafe/Recipe")]
    public class RecipeData : ScriptableObject
    {
        public string id;
        public string displayName;

        [TextArea(2, 4)]
        public string description;

        [TextArea(1, 3)]
        public string hintText;

        public List<IngredientData> requiredIngredients = new List<IngredientData>();
        public Color drinkColor = new Color(0.75f, 0.52f, 0.35f, 1f);
        public bool isIced;
        public int basePrice = 30;
        public Sprite icon;

        /// <summary>
        /// Kiểm tra danh sách nguyên liệu người chơi chọn có khớp công thức (không phân biệt thứ tự) hay không.
        /// </summary>
        public bool Matches(IReadOnlyList<IngredientData> selected)
        {
            if (selected == null || requiredIngredients == null)
                return false;

            if (selected.Count != requiredIngredients.Count)
                return false;

            var counts = new Dictionary<string, int>();
            for (int i = 0; i < requiredIngredients.Count; i++)
            {
                var req = requiredIngredients[i];
                if (req == null || string.IsNullOrEmpty(req.id))
                    return false;

                counts.TryGetValue(req.id, out int c);
                counts[req.id] = c + 1;
            }

            for (int i = 0; i < selected.Count; i++)
            {
                var sel = selected[i];
                if (sel == null || string.IsNullOrEmpty(sel.id))
                    return false;

                if (!counts.TryGetValue(sel.id, out int remaining) || remaining <= 0)
                    return false;

                counts[sel.id] = remaining - 1;
            }

            return true;
        }
    }
}
