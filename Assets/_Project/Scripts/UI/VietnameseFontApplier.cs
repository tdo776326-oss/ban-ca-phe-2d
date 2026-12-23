using UnityEngine;
using UnityEngine.UI;

namespace RainyCafe.UI
{
    /// <summary>
    /// Tự động gán font tiếng Việt cho toàn bộ các Text con khi khởi chạy scene.
    /// </summary>
    public class VietnameseFontApplier : MonoBehaviour
    {
        private void Awake()
        {
            ApplyAll();
        }

        public void ApplyAll()
        {
            Text[] allTexts = GetComponentsInChildren<Text>(true);
            for (int i = 0; i < allTexts.Length; i++)
            {
                VietnameseFontProvider.ApplyToText(allTexts[i]);
            }
        }
    }
}
