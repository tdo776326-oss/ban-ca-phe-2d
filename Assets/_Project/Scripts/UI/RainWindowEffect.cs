using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RainyCafe.UI
{
    /// <summary>
    /// Hiệu ứng mưa rơi ngoài cửa sổ quán và đèn bokeh dịu nhẹ (chạy hoàn toàn trên UI, tương thích 100% URP 2D).
    /// </summary>
    public class RainWindowEffect : MonoBehaviour
    {
        private struct RainDrop
        {
            public RectTransform Rect;
            public float Speed;
            public float DriftX;
        }

        private struct BokehLight
        {
            public Image Img;
            public float Phase;
            public float Speed;
            public float BaseAlpha;
        }

        [SerializeField] private RectTransform rainContainer;
        [SerializeField] private int dropCount = 46;
        [SerializeField] private int bokehCount = 8;

        private readonly List<RainDrop> _drops = new List<RainDrop>();
        private readonly List<BokehLight> _bokehs = new List<BokehLight>();
        private bool _initialized;

        private void Start()
        {
            if (!_initialized)
            {
                InitializeEffects();
            }
        }

        public void SetContainer(RectTransform container)
        {
            rainContainer = container;
        }

        private void InitializeEffects()
        {
            if (rainContainer == null)
            {
                rainContainer = GetComponent<RectTransform>();
            }
            if (rainContainer == null) return;

            var rng = new System.Random(4242);
            float w = rainContainer.rect.width > 10f ? rainContainer.rect.width : 540f;
            float h = rainContainer.rect.height > 10f ? rainContainer.rect.height : 320f;

            // Đèn bokeh mờ ngoài phố đêm
            Color[] bokehPalette =
            {
                new Color(1f, 0.78f, 0.42f, 0.22f),
                new Color(0.55f, 0.78f, 0.98f, 0.18f),
                new Color(0.95f, 0.56f, 0.48f, 0.16f)
            };

            for (int i = 0; i < bokehCount; i++)
            {
                var go = new GameObject($"Bokeh_{i}", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(rainContainer, false);
                var rt = go.GetComponent<RectTransform>();
                float size = rng.Next(18, 42);
                rt.sizeDelta = new Vector2(size, size);
                rt.anchoredPosition = new Vector2(
                    (float)(rng.NextDouble() * (w - 40f) - (w * 0.5f - 20f)),
                    (float)(rng.NextDouble() * (h * 0.45f) - h * 0.28f)
                );

                var img = go.GetComponent<Image>();
                Color c = bokehPalette[i % bokehPalette.Length];
                img.color = c;
                img.raycastTarget = false;

                _bokehs.Add(new BokehLight
                {
                    Img = img,
                    Phase = (float)(rng.NextDouble() * Mathf.PI * 2f),
                    Speed = 0.8f + (float)rng.NextDouble() * 1.1f,
                    BaseAlpha = c.a
                });
            }

            // Hạt mưa rơi chéo nhẹ
            for (int i = 0; i < dropCount; i++)
            {
                var go = new GameObject($"RainDrop_{i}", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(rainContainer, false);
                var rt = go.GetComponent<RectTransform>();
                float length = rng.Next(18, 36);
                rt.sizeDelta = new Vector2(2f, length);
                rt.localRotation = Quaternion.Euler(0f, 0f, -12f);
                rt.anchoredPosition = new Vector2(
                    (float)(rng.NextDouble() * w - w * 0.5f),
                    (float)(rng.NextDouble() * h - h * 0.5f)
                );

                var img = go.GetComponent<Image>();
                float alpha = 0.18f + (float)rng.NextDouble() * 0.32f;
                img.color = new Color(0.75f, 0.88f, 1f, alpha);
                img.raycastTarget = false;

                _drops.Add(new RainDrop
                {
                    Rect = rt,
                    Speed = 280f + (float)rng.NextDouble() * 210f,
                    DriftX = -65f - (float)rng.NextDouble() * 25f
                });
            }

            _initialized = true;
        }

        private void Update()
        {
            if (!_initialized || rainContainer == null) return;

            float w = rainContainer.rect.width > 10f ? rainContainer.rect.width : 540f;
            float h = rainContainer.rect.height > 10f ? rainContainer.rect.height : 320f;
            float halfW = w * 0.5f + 24f;
            float halfH = h * 0.5f + 24f;
            float dt = Time.deltaTime;

            for (int i = 0; i < _drops.Count; i++)
            {
                var d = _drops[i];
                if (d.Rect == null) continue;

                Vector2 pos = d.Rect.anchoredPosition;
                pos.x += d.DriftX * dt;
                pos.y -= d.Speed * dt;

                if (pos.y < -halfH)
                {
                    pos.y = halfH;
                    pos.x = ((i * 53f) % w) - w * 0.5f + 25f;
                }
                if (pos.x < -halfW)
                {
                    pos.x += w + 40f;
                }

                d.Rect.anchoredPosition = pos;
            }

            float time = Time.time;
            for (int i = 0; i < _bokehs.Count; i++)
            {
                var b = _bokehs[i];
                if (b.Img == null) continue;
                Color c = b.Img.color;
                c.a = b.BaseAlpha * (0.65f + 0.35f * Mathf.Sin(time * b.Speed + b.Phase));
                b.Img.color = c;
            }
        }
    }
}
