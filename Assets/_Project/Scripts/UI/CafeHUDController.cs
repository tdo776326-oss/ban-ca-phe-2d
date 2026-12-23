using System.Collections;
using RainyCafe.Core;
using UnityEngine;
using UnityEngine.UI;

namespace RainyCafe.UI
{
    /// <summary>
    /// Điều phối thanh HUD trên cùng, thông báo toast và các bảng pop-up (Sổ tay, Cửa hàng, Cài đặt, Tổng kết, Tiêu đề).
    /// </summary>
    public class CafeHUDController : MonoBehaviour
    {
        [Header("Top Bar")]
        [SerializeField] private Text nightCounterText;
        [SerializeField] private Text coinsText;
        [SerializeField] private Text ambianceBonusText;
        [SerializeField] private Button recipeBookButton;
        [SerializeField] private Button shopButton;
        [SerializeField] private Button settingsButton;

        [Header("Toast Banner")]
        [SerializeField] private GameObject toastRoot;
        [SerializeField] private Text toastText;

        [Header("Sub Panels")]
        [SerializeField] private DialogueBoxUI dialogueBoxUI;
        [SerializeField] private BrewingStationUI brewingStationUI;
        [SerializeField] private RecipeBookUI recipeBookUI;
        [SerializeField] private ShopUI shopUI;
        [SerializeField] private SettingsUI settingsUI;
        [SerializeField] private NightSummaryUI nightSummaryUI;
        [SerializeField] private TitleOverlayUI titleOverlayUI;

        private GameManager _gameManager;
        private Coroutine _toastRoutine;

        public void Configure(
            Text nightTxt,
            Text coinsTxt,
            Text ambianceTxt,
            Button recipeBtn,
            Button shopBtn,
            Button settingsBtn,
            GameObject toastGo,
            Text toastTxt,
            DialogueBoxUI dlgUI,
            BrewingStationUI brewUI,
            RecipeBookUI bookUI,
            ShopUI shpUI,
            SettingsUI setUI,
            NightSummaryUI sumUI,
            TitleOverlayUI titleUI)
        {
            nightCounterText = nightTxt;
            coinsText = coinsTxt;
            ambianceBonusText = ambianceTxt;
            recipeBookButton = recipeBtn;
            shopButton = shopBtn;
            settingsButton = settingsBtn;
            toastRoot = toastGo;
            toastText = toastTxt;
            dialogueBoxUI = dlgUI;
            brewingStationUI = brewUI;
            recipeBookUI = bookUI;
            shopUI = shpUI;
            settingsUI = setUI;
            nightSummaryUI = sumUI;
            titleOverlayUI = titleUI;
        }

        public void Initialize(GameManager gameManager)
        {
            _gameManager = gameManager;

            if (_gameManager != null)
            {
                _gameManager.OnCoinsChanged -= UpdateCoins;
                _gameManager.OnNightProgressChanged -= UpdateNightProgress;
                _gameManager.OnCoinsChanged += UpdateCoins;
                _gameManager.OnNightProgressChanged += UpdateNightProgress;

                if (_gameManager.DecorationManager != null)
                {
                    _gameManager.DecorationManager.OnDecorationsChanged -= UpdateAmbianceBonus;
                    _gameManager.DecorationManager.OnDecorationsChanged += UpdateAmbianceBonus;
                }
            }

            if (recipeBookButton != null)
            {
                recipeBookButton.onClick.RemoveAllListeners();
                recipeBookButton.onClick.AddListener(OpenRecipeBook);
            }
            if (shopButton != null)
            {
                shopButton.onClick.RemoveAllListeners();
                shopButton.onClick.AddListener(OpenShop);
            }
            if (settingsButton != null)
            {
                settingsButton.onClick.RemoveAllListeners();
                settingsButton.onClick.AddListener(OpenSettings);
            }

            dialogueBoxUI?.Initialize(_gameManager?.DialogueSystem);
            brewingStationUI?.Initialize(_gameManager);
            recipeBookUI?.Initialize(_gameManager);
            shopUI?.Initialize(_gameManager);
            settingsUI?.Initialize(_gameManager);
            nightSummaryUI?.Initialize(_gameManager, this);
            titleOverlayUI?.Initialize(_gameManager);

            if (toastRoot != null) toastRoot.SetActive(false);

            UpdateCoins(_gameManager != null && _gameManager.CurrentSave != null ? _gameManager.CurrentSave.coins : 0);
            UpdateAmbianceBonus();
        }

        private void OnDestroy()
        {
            if (_gameManager != null)
            {
                _gameManager.OnCoinsChanged -= UpdateCoins;
                _gameManager.OnNightProgressChanged -= UpdateNightProgress;
                if (_gameManager.DecorationManager != null)
                {
                    _gameManager.DecorationManager.OnDecorationsChanged -= UpdateAmbianceBonus;
                }
            }
        }

        public void ShowTitleScreen(bool canContinue, int savedNight)
        {
            titleOverlayUI?.Show(canContinue, savedNight);
        }

        public void HideTitleScreen()
        {
            titleOverlayUI?.Hide();
        }

        public void ShowOrderCard(string drinkName, string hint)
        {
            dialogueBoxUI?.ShowOrderCard(drinkName, hint);
        }

        public void ClearOrderCard()
        {
            dialogueBoxUI?.ClearOrderCard();
        }

        public void ShowNightSummary(int night, int served, int perfect, int coinsEarned, int decoBonus)
        {
            nightSummaryUI?.Show(night, served, perfect, coinsEarned, decoBonus);
        }

        public void HideNightSummary()
        {
            nightSummaryUI?.Hide();
        }

        public void OpenRecipeBook()
        {
            CloseAllModals();
            recipeBookUI?.Open();
        }

        public void OpenShop()
        {
            CloseAllModals();
            shopUI?.Open();
        }

        public void OpenSettings()
        {
            CloseAllModals();
            settingsUI?.Open();
        }

        public void ToggleSettingsFromShortcut()
        {
            if (settingsUI != null && settingsUI.gameObject.activeSelf)
            {
                settingsUI.Close();
            }
            else if ((recipeBookUI != null && recipeBookUI.gameObject.activeSelf) ||
                     (shopUI != null && shopUI.gameObject.activeSelf))
            {
                CloseAllModals();
            }
            else
            {
                OpenSettings();
            }
        }

        public void CloseAllModals()
        {
            if (recipeBookUI != null) recipeBookUI.gameObject.SetActive(false);
            if (shopUI != null) shopUI.gameObject.SetActive(false);
            if (settingsUI != null) settingsUI.gameObject.SetActive(false);
        }

        public void ShowToast(string message, float duration = 2.2f)
        {
            if (toastRoot == null || toastText == null || !gameObject.activeInHierarchy)
                return;

            if (_toastRoutine != null) StopCoroutine(_toastRoutine);
            _toastRoutine = StartCoroutine(ToastRoutine(message, duration));
        }

        private IEnumerator ToastRoutine(string message, float duration)
        {
            toastText.text = message;
            VietnameseFontProvider.ApplyToText(toastText);
            toastRoot.SetActive(true);
            yield return new WaitForSeconds(duration);
            toastRoot.SetActive(false);
            _toastRoutine = null;
        }

        private void UpdateCoins(int coins)
        {
            if (coinsText != null)
            {
                coinsText.text = $"{coins} xu";
                VietnameseFontProvider.ApplyToText(coinsText);
            }
        }

        private void UpdateNightProgress(int night, int customerIdx, int totalCustomers)
        {
            if (nightCounterText != null)
            {
                nightCounterText.text = customerIdx > 0
                    ? $"Đêm {night}  •  Khách {customerIdx}/{totalCustomers}"
                    : $"Đêm {night}";
                VietnameseFontProvider.ApplyToText(nightCounterText);
            }
        }

        private void UpdateAmbianceBonus()
        {
            if (ambianceBonusText != null && _gameManager?.DecorationManager != null)
            {
                int bonus = _gameManager.DecorationManager.GetTotalTipBonus();
                ambianceBonusText.text = $"Tip quán: +{bonus} xu";
                VietnameseFontProvider.ApplyToText(ambianceBonusText);
            }
        }
    }
}
