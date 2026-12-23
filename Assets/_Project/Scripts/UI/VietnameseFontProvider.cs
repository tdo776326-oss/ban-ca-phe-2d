using UnityEngine;
using UnityEngine.UI;

namespace RainyCafe.UI
{
    /// <summary>
    /// Cung cấp font hệ thống hỗ trợ đầy đủ dấu tiếng Việt cho UnityEngine.UI.Text.
    /// </summary>
    public static class VietnameseFontProvider
    {
        private static Font _regularFont;
        private static Font _boldFont;

        public static Font Regular
        {
            get
            {
                if (_regularFont == null)
                {
                    _regularFont = CreateFont(new[] { "Segoe UI", "Tahoma", "Arial", "DejaVu Sans" }, 28);
                }
                return _regularFont;
            }
        }

        public static Font Bold
        {
            get
            {
                if (_boldFont == null)
                {
                    _boldFont = CreateFont(new[] { "Segoe UI Semibold", "Segoe UI Bold", "Tahoma Bold", "Arial Bold" }, 28);
                    if (_boldFont == null)
                    {
                        _boldFont = Regular;
                    }
                }
                return _boldFont;
            }
        }

        public static void ApplyToText(Text text)
        {
            if (text == null) return;
            bool isBold = text.fontStyle == FontStyle.Bold || text.fontStyle == FontStyle.BoldAndItalic;
            Font target = isBold ? Bold : Regular;
            if (target != null)
            {
                text.font = target;
            }
        }

        private static Font CreateFont(string[] candidates, int size)
        {
            try
            {
                Font f = Font.CreateDynamicFontFromOSFont(candidates, size);
                if (f != null) return f;
            }
            catch
            {
                // Fallback bên dưới
            }

            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
    }
}
