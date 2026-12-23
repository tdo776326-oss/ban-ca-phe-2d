using System;
using System.Collections.Generic;

namespace RainyCafe.Data
{
    /// <summary>
    /// Dữ liệu lưu trữ tiến độ người chơi dưới dạng JSON.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        public int currentNight = 1;
        public int coins = 40;
        public int totalDrinksServed = 0;
        public int totalPerfectOrders = 0;

        public List<string> unlockedRecipeIds = new List<string>();
        public List<string> ownedDecorationIds = new List<string>();
        public List<string> activeDecorationIds = new List<string>();

        public float musicVolume = 0.35f;
        public float rainVolume = 0.55f;
        public float sfxVolume = 0.75f;
        public bool hasPlayedBefore = false;

        public void EnsureDefaults()
        {
            if (currentNight < 1) currentNight = 1;
            if (coins < 0) coins = 0;
            if (unlockedRecipeIds == null) unlockedRecipeIds = new List<string>();
            if (ownedDecorationIds == null) ownedDecorationIds = new List<string>();
            if (activeDecorationIds == null) activeDecorationIds = new List<string>();
        }
    }
}
