using RainyCafe.Core;
using UnityEngine;
using UnityEngine.UI;

namespace RainyCafe.UI
{
    /// <summary>
    /// Bảng tổng kết cuối đêm bán hàng trước khi sang đêm mới hoặc ghé cửa hàng trang trí.
    /// </summary>
    public class NightSummaryUI : MonoBehaviour
    {
        [SerializeField] private Text titleText;
        [SerializeField] private Text statsBodyText;
        [SerializeField] private Button openShopButton;
        [SerializeField] private Button nextNightButton;

        private GameManager _gameManager;
        private CafeHUDController _hud;

        public void Configure(Text title, Text body, Button shopBtn, Button nextBtn)
        {
            titleText = title;
            statsBodyText = body;
            openShopButton = shopBtn;
            nextNightButton = nextBtn;
        }

        public void Initialize(GameManager gameManager, CafeHUDController hud)
        {
            _gameManager = gameManager;
            _hud = hud;

            if (openShopButton != null)
            {
                openShopButton.onClick.RemoveAllListeners();
                openShopButton.onClick.AddListener(() => _hud?.OpenShop());
            }

            if (nextNightButton != null)
            {
                nextNightButton.onClick.RemoveAllListeners();
                nextNightButton.onClick.AddListener(() => _gameManager?.AdvanceToNextNight());
            }

            gameObject.SetActive(false);
        }

        public void Show(int night, int served, int perfect, int coinsEarned, int decoBonus)
        {
            if (titleText != null)
            {
                titleText.text = $"Kết thúc Đêm {night}";
                VietnameseFontProvider.ApplyToText(titleText);
            }

            if (statsBodyText != null)
            {
                statsBodyText.text =
                    $"• Số ly đã phục vụ: {served}\n" +
                    $"• Số ly chuẩn vị: {perfect}/{served}\n" +
                    $"• Tiền thu được tối nay: +{coinsEarned} xu\n" +
                    $"• Thưởng thêm từ không gian quán: +{decoBonus} xu\n\n" +
                    "Ngoài hiên mưa vẫn rơi lất phất. Bạn có thể ghé Cửa hàng để sắm thêm đèn, cây hoặc mèo ngủ trước khi mở quán đêm tiếp theo.";
                VietnameseFontProvider.ApplyToText(statsBodyText);
            }

            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
