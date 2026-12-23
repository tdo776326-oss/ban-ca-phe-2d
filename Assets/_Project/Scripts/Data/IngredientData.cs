using UnityEngine;

namespace RainyCafe.Data
{
    /// <summary>
    /// Định nghĩa một nguyên liệu pha chế (Trà đen, Matcha, Espresso, Sữa tươi, Trân châu, Mật ong, Chanh, Đá viên...).
    /// </summary>
    [CreateAssetMenu(fileName = "Ingredient_", menuName = "Rainy Cafe/Ingredient")]
    public class IngredientData : ScriptableObject
    {
        public string id;
        public string displayName;
        public IngredientCategory category;
        public Color liquidColor = Color.white;
        public Sprite icon;

        [TextArea(2, 4)]
        public string description;
    }
}
