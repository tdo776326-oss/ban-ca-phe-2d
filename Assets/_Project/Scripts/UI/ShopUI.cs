using System.Collections.Generic;
using RainyCafe.Core;
using RainyCafe.Data;
using UnityEngine;
using UnityEngine.UI;

namespace RainyCafe.UI
{
    /// <summary>
    /// Cửa hàng mua và bật/tắt trưng bày đồ trang trí trong quán.
    /// </summary>
    public class ShopUI : MonoBehaviour
    {
        private class ShopRowView
        {
            public GameObject Root;
            public Image Icon;
            public Text Name;
            public Text Description;
            public Text Bonus;
            public Button ActionButton;
            public Image ActionBg;
            public Text ActionText;
        }

        [SerializeField] private Button closeButton;
        [SerializeField] private Text coinsHeaderText;
        [SerializeField] private Transform listContainer;

        private readonly List<ShopRowView> _rows = new List<ShopRowView>();
        private GameManager _gameManager;
        private Sprite _panelSprite;

        public void Configure(Button closeBtn, Text coinsTxt, Transform container, Sprite panelSprite)
        {
            closeButton = closeBtn;
            coinsHeaderText = coinsTxt;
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

            int coins = _gameManager.CurrentSave != null ? _gameManager.CurrentSave.coins : 0;
            if (coinsHeaderText != null)
            {
                coinsHeaderText.text = $"Số xu hiện có: {coins} xu";
                VietnameseFontProvider.ApplyToText(coinsHeaderText);
            }

            var decos = _gameManager.Database.decorations;
            EnsureRows(decos.Count);

            for (int i = 0; i < _rows.Count; i++)
            {
                var row = _rows[i];
                if (i >= decos.Count || decos[i] == null)
                {
                    row.Root.SetActive(false);
                    continue;
                }

                var d = decos[i];
                row.Root.SetActive(true);

                row.Icon.sprite = d.sprite;
                row.Icon.preserveAspect = true;
                row.Name.text = d.displayName;
                row.Description.text = d.description;
                row.Bonus.text = $"+{d.tipBonusPerDrink} xu tip / mỗi ly chuẩn vị";

                bool owned = _gameManager.DecorationManager != null && _gameManager.DecorationManager.IsOwned(d.id);
                bool active = _gameManager.DecorationManager != null && _gameManager.DecorationManager.IsActive(d.id);

                row.ActionButton.onClick.RemoveAllListeners();
                if (!owned)
                {
                    bool canAfford = coins >= d.price;
                    row.ActionButton.interactable = canAfford;
                    row.ActionText.text = $"Mua ({d.price} xu)";
                    row.ActionBg.color = canAfford
                        ? new Color(0.76f, 0.52f, 0.24f, 1f)
                        : new Color(0.32f, 0.28f, 0.26f, 0.8f);
                    row.ActionButton.onClick.AddListener(() => OnBuyClicked(d));
                }
                else
                {
                    row.ActionButton.interactable = true;
                    row.ActionText.text = active ? "Đang trưng bày ✓" : "Đã cất (Bật)";
                    row.ActionBg.color = active
                        ? new Color(0.28f, 0.56f, 0.36f, 1f)
                        : new Color(0.36f, 0.32f, 0.30f, 1f);
                    row.ActionButton.onClick.AddListener(() => OnToggleClicked(d));
                }

                VietnameseFontProvider.ApplyToText(row.Name);
                VietnameseFontProvider.ApplyToText(row.Description);
                VietnameseFontProvider.ApplyToText(row.Bonus);
                VietnameseFontProvider.ApplyToText(row.ActionText);
            }
        }

        private void OnBuyClicked(DecorationData deco)
        {
            if (_gameManager == null || _gameManager.DecorationManager == null) return;
            if (_gameManager.DecorationManager.TryBuyDecoration(deco, _gameManager))
            {
                _gameManager.AudioManager?.PlayCoin();
                Refresh();
            }
        }

        private void OnToggleClicked(DecorationData deco)
        {
            if (_gameManager == null || _gameManager.DecorationManager == null) return;
            _gameManager.AudioManager?.PlayClick();
            _gameManager.DecorationManager.ToggleDecoration(deco, _gameManager);
            Refresh();
        }

        private void EnsureRows(int count)
        {
            while (_rows.Count < count)
            {
                _rows.Add(CreateRow());
            }
        }

        private ShopRowView CreateRow()
        {
            var root = new GameObject($"ShopRow_{_rows.Count}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            root.transform.SetParent(listContainer, false);

            var le = root.GetComponent<LayoutElement>();
            le.preferredHeight = 104f;
            le.minHeight = 104f;

            var bg = root.GetComponent<Image>();
            bg.sprite = _panelSprite;
            bg.type = _panelSprite != null ? Image.Type.Sliced : Image.Type.Simple;
            bg.color = new Color(0.20f, 0.16f, 0.14f, 0.95f);

            var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            iconGo.transform.SetParent(root.transform, false);
            var iconRt = iconGo.GetComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0f, 0.5f);
            iconRt.anchorMax = new Vector2(0f, 0.5f);
            iconRt.pivot = new Vector2(0f, 0.5f);
            iconRt.anchoredPosition = new Vector2(14f, 0f);
            iconRt.sizeDelta = new Vector2(74f, 74f);
            var iconImg = iconGo.GetComponent<Image>();

            var nameTxt = CreateRowText(root.transform, "Name", 100f, 22f, -210f, 28f, 20, FontStyle.Bold, new Color(0.98f, 0.90f, 0.76f, 1f));
            var descTxt = CreateRowText(root.transform, "Desc", 100f, -6f, -210f, 24f, 15, FontStyle.Normal, new Color(0.84f, 0.80f, 0.76f, 0.95f));
            var bonusTxt = CreateRowText(root.transform, "Bonus", 100f, -30f, -210f, 22f, 15, FontStyle.Bold, new Color(0.62f, 0.90f, 0.68f, 1f));

            var btnGo = new GameObject("ActionBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(root.transform, false);
            var btnRt = btnGo.GetComponent<RectTransform>();
            btnRt.anchorMin = new Vector2(1f, 0.5f);
            btnRt.anchorMax = new Vector2(1f, 0.5f);
            btnRt.pivot = new Vector2(1f, 0.5f);
            btnRt.anchoredPosition = new Vector2(-16f, 0f);
            btnRt.sizeDelta = new Vector2(168f, 46f);
            var btnImg = btnGo.GetComponent<Image>();
            btnImg.sprite = _panelSprite;
            btnImg.type = _panelSprite != null ? Image.Type.Sliced : Image.Type.Simple;
            var btn = btnGo.GetComponent<Button>();

            var btnTxtGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            btnTxtGo.transform.SetParent(btnGo.transform, false);
            var btnTxtRt = btnTxtGo.GetComponent<RectTransform>();
            btnTxtRt.anchorMin = Vector2.zero;
            btnTxtRt.anchorMax = Vector2.one;
            btnTxtRt.sizeDelta = Vector2.zero;
            var btnTxt = btnTxtGo.GetComponent<Text>();
            btnTxt.fontSize = 16;
            btnTxt.fontStyle = FontStyle.Bold;
            btnTxt.color = Color.white;
            btnTxt.alignment = TextAnchor.MiddleCenter;
            VietnameseFontProvider.ApplyToText(btnTxt);

            return new ShopRowView
            {
                Root = root,
                Icon = iconImg,
                Name = nameTxt,
                Description = descTxt,
                Bonus = bonusTxt,
                ActionButton = btn,
                ActionBg = btnImg,
                ActionText = btnTxt
            };
        }

        private static Text CreateRowText(Transform parent, string name, float leftPad, float yOffset, float rightPad, float height, int fontSize, FontStyle style, Color color)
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
            t.alignment = TextAnchor.MiddleLeft;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            VietnameseFontProvider.ApplyToText(t);
            return t;
        }
    }
}
