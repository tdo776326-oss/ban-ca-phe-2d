using System;
using System.Collections.Generic;
using UnityEngine;

namespace RainyCafe.Data
{
    /// <summary>
    /// Định nghĩa nhân vật khách hàng và các mẩu chuyện/yêu cầu mỗi lần ghé quán.
    /// </summary>
    [CreateAssetMenu(fileName = "Customer_", menuName = "Rainy Cafe/Customer")]
    public class CustomerData : ScriptableObject
    {
        [Serializable]
        public class CustomerVisitStory
        {
            public RecipeData orderedRecipe;

            [TextArea(1, 3)]
            public string orderSummaryHint;

            [TextArea(2, 4)]
            public string[] introLines;

            [TextArea(2, 4)]
            public string[] perfectReactionLines;

            [TextArea(2, 4)]
            public string[] gentleMissLines;

            public int baseTip = 12;
        }

        public string id;
        public string customerName;
        public string roleTitle;
        public Color accentColor = new Color(0.95f, 0.72f, 0.45f, 1f);
        public Sprite portrait;

        public List<CustomerVisitStory> visits = new List<CustomerVisitStory>();
    }
}
