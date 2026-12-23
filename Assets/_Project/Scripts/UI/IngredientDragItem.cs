using RainyCafe.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RainyCafe.UI
{
    /// <summary>
    /// Thẻ nguyên liệu hỗ trợ cả 2 thao tác: bấm trực tiếp để cho vào cốc, hoặc kéo-thả vào cốc.
    /// </summary>
    public class IngredientDragItem : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Image cardBackground;
        [SerializeField] private Image iconImage;
        [SerializeField] private Text nameText;
        [SerializeField] private Text tagText;

        private IngredientData _ingredient;
        private BrewingStationUI _station;
        private Canvas _rootCanvas;
        private GameObject _dragGhost;
        private RectTransform _ghostRect;
        private bool _isDragging;

        private static readonly Color NormalBg = new Color(0.24f, 0.18f, 0.15f, 0.96f);
        private static readonly Color HoverBg = new Color(0.34f, 0.25f, 0.20f, 1f);

        public IngredientData Ingredient => _ingredient;

        public void Bind(IngredientData ingredient, BrewingStationUI station, Canvas rootCanvas)
        {
            _ingredient = ingredient;
            _station = station;
            _rootCanvas = rootCanvas;

            if (iconImage != null && ingredient != null)
            {
                iconImage.sprite = ingredient.icon;
                iconImage.preserveAspect = true;
            }

            if (nameText != null && ingredient != null)
            {
                nameText.text = ingredient.displayName;
                VietnameseFontProvider.ApplyToText(nameText);
            }

            if (tagText != null && ingredient != null)
            {
                tagText.text = ingredient.category == IngredientCategory.Base ? "Cốt" : "Topping";
                tagText.color = ingredient.category == IngredientCategory.Base
                    ? new Color(0.95f, 0.78f, 0.50f, 1f)
                    : new Color(0.72f, 0.88f, 0.82f, 1f);
                VietnameseFontProvider.ApplyToText(tagText);
            }

            if (cardBackground != null)
            {
                cardBackground.color = NormalBg;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_isDragging || _station == null || _ingredient == null)
                return;

            _station.TryAddIngredientFromUI(_ingredient);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_ingredient == null || _station == null || !_station.CanInteractWithIngredients())
                return;

            if (_rootCanvas == null)
            {
                _rootCanvas = GetComponentInParent<Canvas>();
            }
            if (_rootCanvas == null) return;

            _isDragging = true;
            _dragGhost = new GameObject("DragGhost", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _dragGhost.transform.SetParent(_rootCanvas.transform, false);
            _dragGhost.transform.SetAsLastSibling();

            _ghostRect = _dragGhost.GetComponent<RectTransform>();
            _ghostRect.sizeDelta = new Vector2(78f, 78f);

            var cg = _dragGhost.GetComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            cg.alpha = 0.88f;

            var img = _dragGhost.GetComponent<Image>();
            img.sprite = _ingredient.icon;
            img.preserveAspect = true;
            img.raycastTarget = false;

            UpdateGhostPosition(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_isDragging || _ghostRect == null) return;
            UpdateGhostPosition(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _isDragging = false;
            if (_dragGhost != null)
            {
                Destroy(_dragGhost);
                _dragGhost = null;
                _ghostRect = null;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (cardBackground != null) cardBackground.color = HoverBg;
            transform.localScale = Vector3.one * 1.03f;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (cardBackground != null) cardBackground.color = NormalBg;
            transform.localScale = Vector3.one;
        }

        private void UpdateGhostPosition(PointerEventData eventData)
        {
            if (_rootCanvas == null || _ghostRect == null) return;

            RectTransform canvasRect = _rootCanvas.transform as RectTransform;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvasRect,
                    eventData.position,
                    eventData.pressEventCamera,
                    out Vector2 localPoint))
            {
                _ghostRect.anchoredPosition = localPoint;
            }
        }
    }
}
