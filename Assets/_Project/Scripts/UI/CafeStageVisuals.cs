using System;
using System.Collections;
using System.Collections.Generic;
using RainyCafe.Data;
using RainyCafe.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace RainyCafe.UI
{
    /// <summary>
    /// Điều khiển phần hình ảnh sân khấu quán trà: chân dung khách hàng và các món đồ trang trí đang bật.
    /// </summary>
    public class CafeStageVisuals : MonoBehaviour
    {
        [Serializable]
        public class DecorationSlotView
        {
            public string slotKey;
            public Image targetImage;
            public GameObject glowObject;
        }

        [Header("Customer Visuals")]
        [SerializeField] private RectTransform customerRoot;
        [SerializeField] private CanvasGroup customerCanvasGroup;
        [SerializeField] private Image customerPortraitImage;
        [SerializeField] private Image customerMoodGlow;

        [Header("Decorations")]
        [SerializeField] private List<DecorationSlotView> decorationSlots = new List<DecorationSlotView>();

        private CafeDatabase _database;
        private DecorationManager _decorationManager;
        private Vector2 _baseCustomerPos;
        private bool _hasBasePos;
        private bool _customerVisible;
        private float _hopOffset;

        public void Configure(
            RectTransform custRoot,
            CanvasGroup custGroup,
            Image custPortrait,
            Image custGlow,
            List<DecorationSlotView> slots)
        {
            customerRoot = custRoot;
            customerCanvasGroup = custGroup;
            customerPortraitImage = custPortrait;
            customerMoodGlow = custGlow;
            decorationSlots = slots ?? new List<DecorationSlotView>();
        }

        public void Initialize(CafeDatabase database, DecorationManager decorationManager)
        {
            _database = database;
            if (_decorationManager != null)
            {
                _decorationManager.OnDecorationsChanged -= RefreshDecorations;
            }
            _decorationManager = decorationManager;
            if (_decorationManager != null)
            {
                _decorationManager.OnDecorationsChanged += RefreshDecorations;
            }

            if (customerRoot != null && !_hasBasePos)
            {
                _baseCustomerPos = customerRoot.anchoredPosition;
                _hasBasePos = true;
            }
        }

        private void OnDestroy()
        {
            if (_decorationManager != null)
            {
                _decorationManager.OnDecorationsChanged -= RefreshDecorations;
            }
        }

        private void Update()
        {
            if (_customerVisible && customerRoot != null && _hasBasePos)
            {
                float breath = Mathf.Sin(Time.time * 2.1f) * 3.5f;
                customerRoot.anchoredPosition = _baseCustomerPos + new Vector2(0f, breath + _hopOffset);
            }

            // Nhấp nháy nhẹ cho dây đèn và nhịp thở cho mèo ngủ
            for (int i = 0; i < decorationSlots.Count; i++)
            {
                var slot = decorationSlots[i];
                if (slot == null || slot.targetImage == null || !slot.targetImage.gameObject.activeSelf)
                    continue;

                if (slot.slotKey == "fairy_lights" || slot.slotKey == "lamp")
                {
                    float pulse = 0.88f + 0.12f * Mathf.Sin(Time.time * 2.4f + i);
                    slot.targetImage.color = new Color(1f, 1f, 1f, pulse);
                }
                else if (slot.slotKey == "cat")
                {
                    float scaleY = 1f + 0.03f * Mathf.Sin(Time.time * 1.6f);
                    slot.targetImage.rectTransform.localScale = new Vector3(1f, scaleY, 1f);
                }
            }
        }

        public void HideCustomerImmediate()
        {
            _customerVisible = false;
            if (customerCanvasGroup != null) customerCanvasGroup.alpha = 0f;
            if (customerRoot != null && _hasBasePos) customerRoot.anchoredPosition = _baseCustomerPos + new Vector2(-40f, 0f);
        }

        public IEnumerator ShowCustomerRoutine(CustomerData customer)
        {
            if (customerRoot != null && !_hasBasePos)
            {
                _baseCustomerPos = customerRoot.anchoredPosition;
                _hasBasePos = true;
            }

            if (customerPortraitImage != null && customer != null)
            {
                customerPortraitImage.sprite = customer.portrait;
                customerPortraitImage.preserveAspect = true;
            }

            if (customerMoodGlow != null && customer != null)
            {
                Color g = customer.accentColor;
                g.a = 0.25f;
                customerMoodGlow.color = g;
            }

            _customerVisible = false;
            float elapsed = 0f;
            const float duration = 0.42f;
            Vector2 startPos = _baseCustomerPos + new Vector2(-45f, 0f);

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
                if (customerCanvasGroup != null) customerCanvasGroup.alpha = t;
                if (customerRoot != null) customerRoot.anchoredPosition = Vector2.Lerp(startPos, _baseCustomerPos, t);
                yield return null;
            }

            if (customerCanvasGroup != null) customerCanvasGroup.alpha = 1f;
            if (customerRoot != null) customerRoot.anchoredPosition = _baseCustomerPos;
            _customerVisible = true;
        }

        public IEnumerator HideCustomerRoutine()
        {
            _customerVisible = false;
            float elapsed = 0f;
            const float duration = 0.32f;
            Vector2 endPos = _baseCustomerPos + new Vector2(45f, 0f);

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
                if (customerCanvasGroup != null) customerCanvasGroup.alpha = 1f - t;
                if (customerRoot != null) customerRoot.anchoredPosition = Vector2.Lerp(_baseCustomerPos, endPos, t);
                yield return null;
            }

            if (customerCanvasGroup != null) customerCanvasGroup.alpha = 0f;
        }

        public void PlayCustomerHappyHop()
        {
            if (!gameObject.activeInHierarchy) return;
            StartCoroutine(HappyHopRoutine());
        }

        private IEnumerator HappyHopRoutine()
        {
            float elapsed = 0f;
            const float duration = 0.35f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                _hopOffset = Mathf.Sin(t * Mathf.PI) * 16f;
                yield return null;
            }
            _hopOffset = 0f;
        }

        public void RefreshDecorations()
        {
            if (_database == null || _decorationManager == null) return;

            for (int i = 0; i < decorationSlots.Count; i++)
            {
                var slot = decorationSlots[i];
                if (slot == null || slot.targetImage == null) continue;

                DecorationData activeDeco = null;
                for (int d = 0; d < _database.decorations.Count; d++)
                {
                    var deco = _database.decorations[d];
                    if (deco != null && deco.slotKey == slot.slotKey && _decorationManager.IsActive(deco.id))
                    {
                        activeDeco = deco;
                        break;
                    }
                }

                bool show = activeDeco != null;
                slot.targetImage.gameObject.SetActive(show);
                if (show && activeDeco.sprite != null)
                {
                    slot.targetImage.sprite = activeDeco.sprite;
                    slot.targetImage.preserveAspect = true;
                }

                if (slot.glowObject != null)
                {
                    slot.glowObject.SetActive(show);
                }
            }
        }
    }
}
