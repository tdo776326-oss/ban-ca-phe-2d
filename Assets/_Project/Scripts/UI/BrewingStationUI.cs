using System.Collections.Generic;
using RainyCafe.Core;
using RainyCafe.Data;
using RainyCafe.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace RainyCafe.UI
{
    /// <summary>
    /// Giao diện quầy pha chế: lưới 8 nguyên liệu, cốc tương tác (bấm/kéo-thả), 3 ô thành phần và nút Pha chế / Phục vụ.
    /// </summary>
    public class BrewingStationUI : MonoBehaviour
    {
        [Header("Ingredients")]
        [SerializeField] private Transform ingredientsGridRoot;
        [SerializeField] private IngredientDragItem ingredientItemPrefab;
        [SerializeField] private List<IngredientDragItem> prebuiltItems = new List<IngredientDragItem>();

        [Header("Cup & Slots")]
        [SerializeField] private CupDropZone cupDropZone;
        [SerializeField] private Image cupLiquidImage;
        [SerializeField] private GameObject cupIceBadge;
        [SerializeField] private GameObject cupSteamBadge;
        [SerializeField] private List<Image> slotIcons = new List<Image>();
        [SerializeField] private List<Text> slotLabels = new List<Text>();

        [Header("Status & Actions")]
        [SerializeField] private Text statusText;
        [SerializeField] private Button clearButton;
        [SerializeField] private Button brewButton;
        [SerializeField] private Button serveButton;
        [SerializeField] private CanvasGroup stationCanvasGroup;

        private GameManager _gameManager;
        private BrewingSystem _brewingSystem;
        private Canvas _rootCanvas;

        public void Configure(
            Transform gridRoot,
            List<IngredientDragItem> items,
            CupDropZone dropZone,
            Image liquidImg,
            GameObject iceBadge,
            GameObject steamBadge,
            List<Image> slotsImg,
            List<Text> slotsTxt,
            Text status,
            Button clearBtn,
            Button brewBtn,
            Button serveBtn,
            CanvasGroup canvasGroup)
        {
            ingredientsGridRoot = gridRoot;
            prebuiltItems = items ?? new List<IngredientDragItem>();
            cupDropZone = dropZone;
            cupLiquidImage = liquidImg;
            cupIceBadge = iceBadge;
            cupSteamBadge = steamBadge;
            slotIcons = slotsImg ?? new List<Image>();
            slotLabels = slotsTxt ?? new List<Text>();
            statusText = status;
            clearButton = clearBtn;
            brewButton = brewBtn;
            serveButton = serveBtn;
            stationCanvasGroup = canvasGroup;
        }

        public void Initialize(GameManager gameManager)
        {
            _gameManager = gameManager;
            _rootCanvas = GetComponentInParent<Canvas>();

            if (_brewingSystem != null)
            {
                _brewingSystem.OnCupChanged -= RefreshUI;
                _brewingSystem.OnBrewCompleted -= HandleBrewCompleted;
            }
            if (_gameManager != null)
            {
                _gameManager.OnStateChanged -= HandleGameStateChanged;
            }

            _brewingSystem = _gameManager != null ? _gameManager.BrewingSystem : null;

            if (_brewingSystem != null)
            {
                _brewingSystem.OnCupChanged += RefreshUI;
                _brewingSystem.OnBrewCompleted += HandleBrewCompleted;
            }
            if (_gameManager != null)
            {
                _gameManager.OnStateChanged += HandleGameStateChanged;
            }

            if (cupDropZone != null)
            {
                cupDropZone.Bind(this);
            }

            BindIngredients();

            if (clearButton != null)
            {
                clearButton.onClick.RemoveAllListeners();
                clearButton.onClick.AddListener(() => _brewingSystem?.ClearCup(_gameManager?.AudioManager));
            }
            if (brewButton != null)
            {
                brewButton.onClick.RemoveAllListeners();
                brewButton.onClick.AddListener(() => _brewingSystem?.Brew(_gameManager?.Database, _gameManager?.AudioManager));
            }
            if (serveButton != null)
            {
                serveButton.onClick.RemoveAllListeners();
                serveButton.onClick.AddListener(() => _gameManager?.ServeCurrentDrink());
            }

            RefreshUI();
            HandleGameStateChanged(_gameManager != null ? _gameManager.CurrentState : GameState.Title);
        }

        private void OnDestroy()
        {
            if (_brewingSystem != null)
            {
                _brewingSystem.OnCupChanged -= RefreshUI;
                _brewingSystem.OnBrewCompleted -= HandleBrewCompleted;
            }
            if (_gameManager != null)
            {
                _gameManager.OnStateChanged -= HandleGameStateChanged;
            }
        }

        public bool CanInteractWithIngredients()
        {
            return _gameManager != null
                && _gameManager.CurrentState == GameState.Brewing
                && _brewingSystem != null
                && !_brewingSystem.IsBrewing
                && !_brewingSystem.IsBrewed
                && _brewingSystem.SelectedIngredients.Count < BrewingSystem.MaxIngredients;
        }

        public bool TryAddIngredientFromUI(IngredientData ingredient)
        {
            if (_gameManager == null || _gameManager.CurrentState != GameState.Brewing || _brewingSystem == null)
                return false;

            bool added = _brewingSystem.TryAddIngredient(ingredient, _gameManager.AudioManager);
            if (added && cupDropZone != null)
            {
                cupDropZone.PlayBounce();
            }
            return added;
        }

        private void BindIngredients()
        {
            if (_gameManager == null || _gameManager.Database == null) return;
            var list = _gameManager.Database.ingredients;

            for (int i = 0; i < prebuiltItems.Count; i++)
            {
                var item = prebuiltItems[i];
                if (item == null) continue;
                if (i < list.Count && list[i] != null)
                {
                    item.gameObject.SetActive(true);
                    item.Bind(list[i], this, _rootCanvas);
                }
                else
                {
                    item.gameObject.SetActive(false);
                }
            }
        }

        private void HandleBrewCompleted(RecipeData recipe)
        {
            RefreshUI();
        }

        private void HandleGameStateChanged(GameState state)
        {
            bool canBrewPhase = state == GameState.Brewing;
            if (stationCanvasGroup != null)
            {
                stationCanvasGroup.interactable = canBrewPhase;
                stationCanvasGroup.alpha = canBrewPhase ? 1f : 0.65f;
            }
            RefreshUI();
        }

        public void RefreshUI()
        {
            if (_brewingSystem == null) return;

            var selected = _brewingSystem.SelectedIngredients;

            // Cập nhật 3 ô nguyên liệu
            for (int i = 0; i < BrewingSystem.MaxIngredients; i++)
            {
                bool filled = i < selected.Count && selected[i] != null;
                if (i < slotIcons.Count && slotIcons[i] != null)
                {
                    slotIcons[i].enabled = filled;
                    if (filled)
                    {
                        slotIcons[i].sprite = selected[i].icon;
                        slotIcons[i].preserveAspect = true;
                    }
                }
                if (i < slotLabels.Count && slotLabels[i] != null)
                {
                    slotLabels[i].text = filled ? selected[i].displayName : $"Ô {i + 1}";
                    slotLabels[i].color = filled
                        ? new Color(0.98f, 0.94f, 0.88f, 1f)
                        : new Color(0.62f, 0.56f, 0.52f, 0.85f);
                    VietnameseFontProvider.ApplyToText(slotLabels[i]);
                }
            }

            // Cập nhật mực nước trong cốc
            if (cupLiquidImage != null)
            {
                float fillRatio = _brewingSystem.IsBrewed ? 1f : (float)selected.Count / BrewingSystem.MaxIngredients;
                cupLiquidImage.fillAmount = fillRatio;
                cupLiquidImage.color = _brewingSystem.CurrentLiquidColor;
            }

            if (cupIceBadge != null)
            {
                cupIceBadge.SetActive(selected.Count > 0 && _brewingSystem.HasIce);
            }

            if (cupSteamBadge != null)
            {
                cupSteamBadge.SetActive(_brewingSystem.IsBrewed && !_brewingSystem.HasIce);
            }

            // Cập nhật trạng thái chữ & nút bấm
            bool isBrewingPhase = _gameManager != null && _gameManager.CurrentState == GameState.Brewing;
            if (statusText != null)
            {
                if (!isBrewingPhase)
                {
                    statusText.text = "Hãy lắng nghe câu chuyện của khách...";
                }
                else if (_brewingSystem.IsBrewing)
                {
                    statusText.text = "Đang pha chế nhẹ nhàng...";
                }
                else if (_brewingSystem.IsBrewed)
                {
                    statusText.text = _brewingSystem.BrewedRecipe != null
                        ? $"Hoàn thành: {_brewingSystem.BrewedRecipe.displayName}"
                        : "Hoàn thành: Đồ uống thử nghiệm";
                }
                else
                {
                    statusText.text = $"Chọn hoặc kéo 3 nguyên liệu vào cốc ({selected.Count}/3)";
                }
                VietnameseFontProvider.ApplyToText(statusText);
            }

            if (clearButton != null)
            {
                clearButton.interactable = isBrewingPhase && !_brewingSystem.IsBrewing && (selected.Count > 0 || _brewingSystem.IsBrewed);
            }
            if (brewButton != null)
            {
                brewButton.interactable = isBrewingPhase && _brewingSystem.CanBrew();
            }
            if (serveButton != null)
            {
                serveButton.interactable = isBrewingPhase && _brewingSystem.IsBrewed;
            }
        }
    }
}
