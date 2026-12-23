using System.Collections.Generic;
using RainyCafe.Core;
using RainyCafe.Data;
using UnityEngine;
using UnityEngine.UI;

namespace RainyCafe.UI
{
    /// <summary>
    /// Sổ tay công thức hiển thị toàn bộ các món đồ uống và nguyên liệu cấu thành.
    /// </summary>
    public class RecipeBookUI : MonoBehaviour
    {
        public class RecipeRowView
        {
            public GameObject Root;
            public Image Swatch;
            public Text Title;
            public Text Ingredients;
            public Text Description;
            public Text Badge;
        }

        [SerializeField] private Button closeButton;
        [SerializeField] private Transform listContainer;

        private readonly List<RecipeRowView> _rows = new List<RecipeRowView>();
        private GameManager _gameManager;
        private Sprite _panelSprite;

        public void Configure(Button closeBtn, Transform container, Sprite panelSprite)
        {
            closeButton = closeBtn;
            listContainer = container;
            _panelSprite = panelSprite;
        }

        public void Initialize(GameManager gameManager)
        {
            _gameManager = gameManager;
            if (closeButton != null)
            {
                closeButton.onClick.RemoveAllListeners();
                closeButton.onClick.AddListener(Close);
            }
            gameObject.SetActive(false);
        }

        public void Open()
        {
            _gameManager?.AudioManager?.PlayClick();
            gameObject.SetActive(true);
            Refresh();
        }

        public void Close()
        {
            _gameManager?.AudioManager?.PlayClick();
            gameObject.SetActive(false);
        }

        public void Refresh()
        {
            if (_gameManager == null || _gameManager.Database == null || listContainer == null)
                return;

            var recipes = _gameManager.Database.recipes;
            EnsureRows(recipes.Count);

            for (int i = 0; i < _rows.Count; i++)
            {
                var row = _rows[i];
                if (i >= recipes.Count || recipes[i] == null)
                {
                    row.Root.SetActive(false);
                    continue;
                }

                var r = recipes[i];
                row.Root.SetActive(true);
                row.Swatch.color = r.drinkColor;
                row.Title.text = $"{r.displayName}  •  {r.basePrice} xu";

                var ingNames = new List<string>();
                for (int k = 0; k < r.requiredIngredients.Count; k++)
                {
                    if (r.requiredIngredients[k] != null)
                        ingNames.Add(r.requiredIngredients[k].displayName);
                }
                row.Ingredients.text = "Nguyên liệu: " + string.Join(" + ", ingNames);
                row.Description.text = r.description;

                bool unlocked = _gameManager.CurrentSave != null && _gameManager.CurrentSave.unlockedRecipeIds.Contains(r.id);
                row.Badge.text = unlocked ? "Đã pha ✓" : "Chưa thử";
                row.Badge.color = unlocked
                    ? new Color(0.55f, 0.90f, 0.62f, 1f)
                    : new Color(0.82f, 0.76f, 0.68f, 0.85f);

                VietnameseFontProvider.ApplyToText(row.Title);
                VietnameseFontProvider.ApplyToText(row.Ingredients);
                VietnameseFontProvider.ApplyToText(row.Description);
                VietnameseFontProvider.ApplyToText(row.Badge);
            }
        }

        private void EnsureRows(int count)
        {
            while (_rows.Count < count)
            {
                _rows.Add(CreateRow());
            }
        }

        private RecipeRowView CreateRow()
        {
            var root = new GameObject($"RecipeRow_{_rows.Count}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            root.transform.SetParent(listContainer, false);

            var le = root.GetComponent<LayoutElement>();
            le.preferredHeight = 98f;
            le.minHeight = 98f;

            var bg = root.GetComponent<Image>();
            bg.sprite = _panelSprite;
            bg.type = _panelSprite != null ? Image.Type.Sliced : Image.Type.Simple;
            bg.color = new Color(0.20f, 0.16f, 0.14f, 0.95f);

            var swatchGo = new GameObject("Swatch", typeof(RectTransform), typeof(Image));
            swatchGo.transform.SetParent(root.transform, false);
            var swatchRt = swatchGo.GetComponent<RectTransform>();
            swatchRt.anchorMin = new Vector2(0f, 0.5f);
            swatchRt.anchorMax = new Vector2(0f, 0.5f);
            swatchRt.pivot = new Vector2(0f, 0.5f);
            swatchRt.anchoredPosition = new Vector2(16f, 0f);
            swatchRt.sizeDelta = new Vector2(54f, 54f);
            var swatchImg = swatchGo.GetComponent<Image>();
            swatchImg.sprite = _panelSprite;
            swatchImg.type = _panelSprite != null ? Image.Type.Sliced : Image.Type.Simple;

            var title = CreateRowText(root.transform, "Title", 86f, 22f, -150f, 28f, 20, FontStyle.Bold, new Color(0.98f, 0.90f, 0.76f, 1f), TextAnchor.MiddleLeft);
            var ingredients = CreateRowText(root.transform, "Ingredients", 86f, -6f, -150f, 24f, 16, FontStyle.Normal, new Color(0.78f, 0.88f, 0.82f, 1f), TextAnchor.MiddleLeft);
            var desc = CreateRowText(root.transform, "Desc", 86f, -31f, -150f, 24f, 15, FontStyle.Normal, new Color(0.82f, 0.78f, 0.74f, 0.95f), TextAnchor.MiddleLeft);

            var badgeGo = new GameObject("Badge", typeof(RectTransform), typeof(Text));
            badgeGo.transform.SetParent(root.transform, false);
            var badgeRt = badgeGo.GetComponent<RectTransform>();
            badgeRt.anchorMin = new Vector2(1f, 0.5f);
            badgeRt.anchorMax = new Vector2(1f, 0.5f);
            badgeRt.pivot = new Vector2(1f, 0.5f);
            badgeRt.anchoredPosition = new Vector2(-18f, 0f);
            badgeRt.sizeDelta = new Vector2(115f, 36f);
            var badgeTxt = badgeGo.GetComponent<Text>();
            badgeTxt.fontSize = 16;
            badgeTxt.fontStyle = FontStyle.Bold;
            badgeTxt.alignment = TextAnchor.MiddleRight;

            return new RecipeRowView
            {
                Root = root,
                Swatch = swatchImg,
                Title = title,
                Ingredients = ingredients,
                Description = desc,
                Badge = badgeTxt
            };
        }

        private static Text CreateRowText(Transform parent, string name, float leftPad, float yOffset, float rightPad, float height, int fontSize, FontStyle style, Color color, TextAnchor align)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0.5f);
            rt.anchorMax = new Vector2(1f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(leftPad, yOffset - height * 0.5f);
            rt.offsetMax = new Vector2(rightPad, yOffset + height * 0.5f);

            var t = go.GetComponent<Text>();
            t.fontSize = fontSize;
            t.fontStyle = style;
            t.color = color;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            VietnameseFontProvider.ApplyToText(t);
            return t;
        }
    }
}
