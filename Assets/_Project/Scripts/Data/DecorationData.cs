using UnityEngine;

namespace RainyCafe.Data
{
    /// <summary>
    /// Vật phẩm trang trí quán có thể mua bằng xu và bật/tắt trưng bày.
    /// </summary>
    [CreateAssetMenu(fileName = "Decoration_", menuName = "Rainy Cafe/Decoration")]
    public class DecorationData : ScriptableObject
    {
        public string id;
        public string displayName;

        [TextArea(2, 4)]
        public string description;

        public int price = 50;
        public int tipBonusPerDrink = 4;

        [Tooltip("Khóa vị trí trong quán: fairy_lights, plant, cat, lamp, vinyl, painting")]
        public string slotKey;

        public Sprite sprite;
    }
}
