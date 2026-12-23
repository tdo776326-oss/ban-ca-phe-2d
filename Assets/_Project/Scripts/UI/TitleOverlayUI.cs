using RainyCafe.Core;
using UnityEngine;
using UnityEngine.UI;

namespace RainyCafe.UI
{
    /// <summary>
    /// Màn hình mở đầu nhẹ nhàng phủ trên khung cảnh quán đêm mưa.
    /// </summary>
    public class TitleOverlayUI : MonoBehaviour
    {
        [SerializeField] private Button continueButton;
        [SerializeField] private Text continueLabel;
        [SerializeField] private Button newGameButton;

        private GameManager _gameManager;

        public void Configure(Button contBtn, Text contLbl, Button newBtn)
        {
            continueButton = contBtn;
            continueLabel = contLbl;
            newGameButton = newBtn;
        }

        public void Initialize(GameManager gameManager)
        {
            _gameManager = gameManager;

            if (continueButton != null)
            {
                continueButton.onClick.RemoveAllListeners();
                continueButton.onClick.AddListener(() => _gameManager?.ContinueGame());
            }

            if (newGameButton != null)
            {
                newGameButton.onClick.RemoveAllListeners();
                newGameButton.onClick.AddListener(() => _gameManager?.StartNewGame());
            }
        }

        public void Show(bool canContinue, int savedNight)
        {
            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(canContinue);
            }

            if (continueLabel != null)
            {
                continueLabel.text = $"Tiếp tục (Đêm {savedNight})";
                VietnameseFontProvider.ApplyToText(continueLabel);
            }

            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
