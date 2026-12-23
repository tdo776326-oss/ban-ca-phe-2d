using UnityEngine;

namespace RainyCafe.UI
{
    /// <summary>
    /// Tạo sprite/texture 2D thủ công bằng code (phong cách vẽ phẳng ấm áp)
    /// để dự án chạy ngay với đầy đủ hình ảnh mà không cần tải asset ngoài.
    /// </summary>
    public static class SpriteTextureGenerator
    {
        public static Texture2D CreateRoundedPanelTexture(int width = 128, int height = 128, int radius = 22)
        {
            var tex = CreateBlank(width, height);
            FillRoundedRect(tex, 0, 0, width, height, radius, Color.white);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateSoftCircleTexture(int size = 64)
        {
            var tex = CreateBlank(size, size);
            float r = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - r;
                    float dy = y + 0.5f - r;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / r;
                    float a = Mathf.Clamp01(1f - d);
                    a = a * a;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateWindowSkyTexture(int width = 512, int height = 320)
        {
            var tex = CreateBlank(width, height);
            Color bottomSky = new Color(0.11f, 0.14f, 0.24f, 1f);
            Color topSky = new Color(0.05f, 0.06f, 0.13f, 1f);

            for (int y = 0; y < height; y++)
            {
                float t = (float)y / height;
                Color row = Color.Lerp(bottomSky, topSky, t);
                for (int x = 0; x < width; x++)
                {
                    tex.SetPixel(x, y, row);
                }
            }

            // Ánh trăng dịu phía trên bên phải
            DrawCircle(tex, width * 0.78f, height * 0.78f, 36f, new Color(0.98f, 0.94f, 0.78f, 0.16f));
            DrawCircle(tex, width * 0.78f, height * 0.78f, 24f, new Color(0.99f, 0.95f, 0.80f, 0.92f));
            DrawCircle(tex, width * 0.78f + 9f, height * 0.78f + 4f, 20f, Color.Lerp(bottomSky, topSky, 0.78f));

            // Những ngôi sao nhỏ
            var rng = new System.Random(108);
            for (int i = 0; i < 26; i++)
            {
                float sx = rng.Next(20, width - 20);
                float sy = rng.Next((int)(height * 0.45f), height - 16);
                DrawCircle(tex, sx, sy, 1.4f, new Color(1f, 0.97f, 0.88f, 0.45f + (float)rng.NextDouble() * 0.4f));
            }

            // Đường chân trời thành phố
            Color buildingBack = new Color(0.07f, 0.09f, 0.17f, 1f);
            Color buildingFront = new Color(0.04f, 0.05f, 0.11f, 1f);
            int[] backHeights = { 90, 130, 105, 155, 115, 142, 95, 128, 110, 145 };
            int segW = width / backHeights.Length + 2;
            for (int i = 0; i < backHeights.Length; i++)
            {
                FillRect(tex, i * (width / backHeights.Length), 0, segW, backHeights[i], buildingBack);
            }

            int[] frontHeights = { 65, 110, 82, 124, 72, 98, 118, 76, 92 };
            int fSegW = width / frontHeights.Length + 4;
            for (int i = 0; i < frontHeights.Length; i++)
            {
                int bx = i * (width / frontHeights.Length);
                int bh = frontHeights[i];
                FillRect(tex, bx, 0, fSegW, bh, buildingFront);

                // Cửa sổ vàng ấm rải rác
                for (int wy = 14; wy < bh - 14; wy += 18)
                {
                    for (int wx = bx + 8; wx < bx + fSegW - 10; wx += 14)
                    {
                        if (rng.NextDouble() > 0.62)
                        {
                            Color winCol = rng.NextDouble() > 0.25
                                ? new Color(1f, 0.78f, 0.42f, 0.85f)
                                : new Color(0.60f, 0.84f, 0.96f, 0.60f);
                            FillRect(tex, wx, wy, 7, 9, winCol);
                        }
                    }
                }
            }

            tex.Apply();
            return tex;
        }

        public static Texture2D CreateCupBodyTexture(int size = 192)
        {
            var tex = CreateBlank(size, size);
            Color ceramicOutline = new Color(0.84f, 0.78f, 0.72f, 1f);
            Color ceramicBody = new Color(0.95f, 0.92f, 0.87f, 1f);
            Color ceramicInner = new Color(0.32f, 0.24f, 0.20f, 1f);

            // Quai cốc bên phải
            DrawRing(tex, size * 0.74f, size * 0.46f, 22f, 12f, ceramicOutline);
            DrawRing(tex, size * 0.74f, size * 0.46f, 20f, 13f, ceramicBody);

            // Đĩa lót nhẹ bên dưới
            DrawEllipse(tex, size * 0.46f, size * 0.15f, 56f, 10f, new Color(0.78f, 0.71f, 0.64f, 0.9f));
            DrawEllipse(tex, size * 0.46f, size * 0.165f, 48f, 7f, new Color(0.90f, 0.85f, 0.79f, 1f));

            // Thân cốc bo tròn đáy
            FillRoundedRect(tex, (int)(size * 0.20f), (int)(size * 0.17f), (int)(size * 0.52f), (int)(size * 0.56f), 26, ceramicOutline);
            FillRoundedRect(tex, (int)(size * 0.215f), (int)(size * 0.185f), (int)(size * 0.49f), (int)(size * 0.53f), 24, ceramicBody);

            // Miệng cốc phía trên
            DrawEllipse(tex, size * 0.46f, size * 0.72f, size * 0.255f, 14f, ceramicOutline);
            DrawEllipse(tex, size * 0.46f, size * 0.72f, size * 0.23f, 10f, ceramicInner);

            // Điểm nhấn ánh sáng thân cốc
            FillRoundedRect(tex, (int)(size * 0.255f), (int)(size * 0.28f), 8, (int)(size * 0.30f), 4, new Color(1f, 1f, 1f, 0.45f));

            tex.Apply();
            return tex;
        }

        public static Texture2D CreateCupFillTexture(int size = 192)
        {
            var tex = CreateBlank(size, size);
            FillRoundedRect(tex, (int)(size * 0.24f), (int)(size * 0.21f), (int)(size * 0.44f), (int)(size * 0.47f), 20, Color.white);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateIngredientTexture(string id, int size = 96)
        {
            var tex = CreateBlank(size, size);
            float c = size * 0.5f;

            switch (id)
            {
                case "black_tea":
                    // Tách trà nhỏ & lá trà xanh ấm
                    DrawEllipse(tex, c, 28f, 26f, 8f, new Color(0.86f, 0.80f, 0.72f, 1f));
                    FillRoundedRect(tex, 24, 28, 48, 30, 14, new Color(0.92f, 0.87f, 0.80f, 1f));
                    DrawEllipse(tex, c, 57f, 23f, 7f, new Color(0.62f, 0.25f, 0.14f, 1f));
                    DrawEllipse(tex, c + 16f, 68f, 12f, 6f, new Color(0.32f, 0.62f, 0.34f, 1f));
                    break;

                case "matcha":
                    // Chén matcha gốm tối màu + bột trà xanh mịn
                    FillRoundedRect(tex, 20, 24, 56, 36, 16, new Color(0.28f, 0.24f, 0.22f, 1f));
                    DrawEllipse(tex, c, 58f, 26f, 9f, new Color(0.38f, 0.72f, 0.35f, 1f));
                    DrawEllipse(tex, c - 4f, 60f, 15f, 5f, new Color(0.55f, 0.84f, 0.48f, 0.9f));
                    break;

                case "espresso":
                    // Ly espresso + hạt cà phê rang
                    FillRoundedRect(tex, 26, 22, 44, 34, 10, new Color(0.88f, 0.84f, 0.78f, 1f));
                    DrawEllipse(tex, c, 55f, 20f, 7f, new Color(0.26f, 0.15f, 0.10f, 1f));
                    DrawEllipse(tex, c, 56f, 14f, 4f, new Color(0.68f, 0.46f, 0.26f, 0.9f));
                    DrawEllipse(tex, 66f, 70f, 9f, 6f, new Color(0.32f, 0.18f, 0.11f, 1f));
                    break;

                case "milk":
                    // Bình sữa thủy tinh cổ điển
                    FillRoundedRect(tex, 32, 18, 32, 46, 10, new Color(0.85f, 0.92f, 0.97f, 1f));
                    FillRoundedRect(tex, 35, 20, 26, 38, 8, new Color(0.98f, 0.97f, 0.94f, 1f));
                    FillRoundedRect(tex, 38, 62, 20, 14, 4, new Color(0.88f, 0.94f, 0.98f, 1f));
                    FillRoundedRect(tex, 36, 73, 24, 6, 3, new Color(0.56f, 0.76f, 0.92f, 1f));
                    break;

                case "pearls":
                    // Trân châu đường đen óng ánh
                    DrawEllipse(tex, c, 28f, 28f, 10f, new Color(0.42f, 0.24f, 0.14f, 0.7f));
                    DrawCircle(tex, 34f, 36f, 9f, new Color(0.14f, 0.10f, 0.10f, 1f));
                    DrawCircle(tex, 50f, 34f, 9f, new Color(0.16f, 0.11f, 0.10f, 1f));
                    DrawCircle(tex, 62f, 40f, 8.5f, new Color(0.13f, 0.09f, 0.09f, 1f));
                    DrawCircle(tex, 42f, 50f, 9f, new Color(0.16f, 0.11f, 0.10f, 1f));
                    DrawCircle(tex, 56f, 53f, 8.5f, new Color(0.14f, 0.10f, 0.10f, 1f));
                    DrawCircle(tex, 31f, 39f, 2.5f, new Color(0.72f, 0.56f, 0.44f, 0.8f));
                    DrawCircle(tex, 39f, 53f, 2.5f, new Color(0.72f, 0.56f, 0.44f, 0.8f));
                    break;

                case "honey":
                    // Hũ mật ong vàng óng
                    FillRoundedRect(tex, 26, 20, 44, 46, 14, new Color(0.96f, 0.68f, 0.16f, 1f));
                    FillRoundedRect(tex, 31, 26, 34, 34, 10, new Color(1f, 0.82f, 0.30f, 1f));
                    FillRoundedRect(tex, 30, 64, 36, 10, 4, new Color(0.55f, 0.34f, 0.18f, 1f));
                    DrawCircle(tex, 42f, 46f, 5f, new Color(1f, 0.96f, 0.82f, 0.7f));
                    break;

                case "lemon":
                    // Lát chanh vàng tươi
                    DrawCircle(tex, c, c, 28f, new Color(0.96f, 0.84f, 0.20f, 1f));
                    DrawCircle(tex, c, c, 23f, new Color(0.99f, 0.96f, 0.78f, 1f));
                    DrawCircle(tex, c, c, 20f, new Color(0.98f, 0.88f, 0.32f, 1f));
                    FillRect(tex, (int)c - 1, (int)c - 20, 2, 40, new Color(1f, 0.97f, 0.84f, 0.9f));
                    FillRect(tex, (int)c - 20, (int)c - 1, 40, 2, new Color(1f, 0.97f, 0.84f, 0.9f));
                    break;

                default: // ice
                    // Những viên đá mát lạnh trong suốt
                    FillRoundedRect(tex, 22, 24, 28, 28, 6, new Color(0.68f, 0.88f, 0.98f, 0.95f));
                    FillRoundedRect(tex, 26, 28, 20, 20, 4, new Color(0.86f, 0.96f, 1f, 0.9f));
                    FillRoundedRect(tex, 44, 38, 30, 30, 6, new Color(0.62f, 0.85f, 0.98f, 0.95f));
                    FillRoundedRect(tex, 48, 42, 22, 22, 4, new Color(0.88f, 0.97f, 1f, 0.9f));
                    break;
            }

            tex.Apply();
            return tex;
        }

        public static Texture2D CreateCustomerPortraitTexture(string id, int width = 256, int height = 280)
        {
            var tex = CreateBlank(width, height);
            float cx = width * 0.5f;

            Color skin = new Color(0.95f, 0.80f, 0.70f, 1f);
            Color skinShadow = new Color(0.87f, 0.69f, 0.58f, 1f);
            Color hair = new Color(0.16f, 0.13f, 0.14f, 1f);
            Color shirt = new Color(0.28f, 0.36f, 0.48f, 1f);
            Color accent = new Color(0.90f, 0.66f, 0.38f, 1f);

            switch (id)
            {
                case "minh": // Lập trình viên, áo hoodie xanh trầm, đeo kính
                    shirt = new Color(0.24f, 0.34f, 0.46f, 1f);
                    hair = new Color(0.14f, 0.13f, 0.16f, 1f);
                    accent = new Color(0.55f, 0.75f, 0.92f, 1f);
                    break;
                case "linh": // Họa sĩ minh họa, mũ nồi đỏ rượu, khăn ấm
                    shirt = new Color(0.56f, 0.25f, 0.28f, 1f);
                    hair = new Color(0.26f, 0.16f, 0.14f, 1f);
                    accent = new Color(0.94f, 0.78f, 0.46f, 1f);
                    break;
                case "hung": // Nhạc công acoustic, áo khoác nâu da, râu nhẹ
                    skin = new Color(0.88f, 0.70f, 0.58f, 1f);
                    skinShadow = new Color(0.78f, 0.60f, 0.48f, 1f);
                    shirt = new Color(0.42f, 0.26f, 0.18f, 1f);
                    hair = new Color(0.22f, 0.17f, 0.15f, 1f);
                    accent = new Color(0.84f, 0.62f, 0.34f, 1f);
                    break;
                case "vy": // Sinh viên văn học, áo len xanh rêu, tóc búi cao
                    shirt = new Color(0.28f, 0.44f, 0.34f, 1f);
                    hair = new Color(0.17f, 0.12f, 0.12f, 1f);
                    accent = new Color(0.86f, 0.90f, 0.74f, 1f);
                    break;
                case "lan": // Bà chủ tiệm hoa về hưu, tóc bạc ấm áp, khăn choàng tím nhạt
                    skin = new Color(0.94f, 0.80f, 0.72f, 1f);
                    shirt = new Color(0.48f, 0.36f, 0.52f, 1f);
                    hair = new Color(0.84f, 0.83f, 0.86f, 1f);
                    accent = new Color(0.96f, 0.82f, 0.66f, 1f);
                    break;
            }

            // Vai và thân áo
            DrawEllipse(tex, cx, 42f, 92f, 68f, shirt);
            FillRect(tex, (int)(cx - 92), 0, 184, 44, shirt);

            // Tóc sau cho nhân vật nữ / tóc dài
            if (id == "linh")
            {
                DrawEllipse(tex, cx, 160f, 58f, 64f, hair);
            }
            else if (id == "vy")
            {
                DrawCircle(tex, cx, 232f, 26f, hair); // Búi tóc
                DrawEllipse(tex, cx, 174f, 52f, 52f, hair);
            }
            else if (id == "lan")
            {
                DrawEllipse(tex, cx, 182f, 56f, 54f, hair);
            }

            // Cổ
            FillRoundedRect(tex, (int)(cx - 17), 92, 34, 42, 10, skinShadow);

            // Chi tiết áo/khăn
            if (id == "linh" || id == "lan")
            {
                DrawEllipse(tex, cx, 98f, 44f, 18f, accent);
            }
            else if (id == "minh")
            {
                // Dây áo hoodie
                FillRect(tex, (int)(cx - 14), 56, 4, 38, new Color(0.88f, 0.88f, 0.90f, 0.9f));
                FillRect(tex, (int)(cx + 10), 56, 4, 38, new Color(0.88f, 0.88f, 0.90f, 0.9f));
            }
            else if (id == "hung")
            {
                // Dây đeo đàn guitar chéo vai
                for (int i = 0; i < 90; i++)
                {
                    DrawCircle(tex, cx - 55f + i * 0.9f, 96f - i * 0.85f, 7f, accent);
                }
            }

            // Khuôn mặt
            DrawEllipse(tex, cx, 166f, 45f, 52f, skin);

            // Tai
            DrawCircle(tex, cx - 44f, 162f, 8f, skinShadow);
            DrawCircle(tex, cx + 44f, 162f, 8f, skinShadow);

            // Mái tóc phía trước
            DrawEllipse(tex, cx, 206f, 46f, 24f, hair);
            if (id == "minh" || id == "hung")
            {
                DrawEllipse(tex, cx - 22f, 198f, 24f, 14f, hair);
                DrawEllipse(tex, cx + 18f, 200f, 22f, 12f, hair);
            }
            else if (id == "linh")
            {
                // Mũ nồi nghiêng đáng yêu
                DrawEllipse(tex, cx + 10f, 224f, 50f, 20f, new Color(0.68f, 0.22f, 0.26f, 1f));
                DrawCircle(tex, cx + 12f, 244f, 5f, new Color(0.55f, 0.16f, 0.20f, 1f));
            }
            else if (id == "lan")
            {
                DrawEllipse(tex, cx - 18f, 202f, 28f, 16f, hair);
                DrawEllipse(tex, cx + 18f, 202f, 28f, 16f, hair);
            }

            // Má hồng ấm áp
            DrawEllipse(tex, cx - 24f, 152f, 10f, 5f, new Color(0.95f, 0.56f, 0.52f, 0.35f));
            DrawEllipse(tex, cx + 24f, 152f, 10f, 5f, new Color(0.95f, 0.56f, 0.52f, 0.35f));

            // Mắt & lông mày
            Color eyeCol = new Color(0.14f, 0.11f, 0.12f, 1f);
            DrawCircle(tex, cx - 17f, 166f, 4.2f, eyeCol);
            DrawCircle(tex, cx + 17f, 166f, 4.2f, eyeCol);
            DrawCircle(tex, cx - 16f, 167.5f, 1.4f, Color.white);
            DrawCircle(tex, cx + 18f, 167.5f, 1.4f, Color.white);

            FillRect(tex, (int)(cx - 24), 175, 14, 3, hair);
            FillRect(tex, (int)(cx + 10), 175, 14, 3, hair);

            // Kính cho Minh & Bà Lan
            if (id == "minh" || id == "lan")
            {
                Color frame = id == "minh" ? new Color(0.16f, 0.18f, 0.22f, 1f) : new Color(0.76f, 0.62f, 0.30f, 1f);
                DrawRing(tex, cx - 17f, 166f, 11f, 8.5f, frame);
                DrawRing(tex, cx + 17f, 166f, 11f, 8.5f, frame);
                FillRect(tex, (int)(cx - 6), 166, 12, 2, frame);
            }

            // Râu nhẹ cho chú Hùng
            if (id == "hung")
            {
                DrawEllipse(tex, cx, 130f, 26f, 14f, new Color(0.24f, 0.18f, 0.16f, 0.65f));
            }

            // Nụ cười dịu nhẹ
            DrawSmile(tex, cx, 140f, 12f, new Color(0.55f, 0.30f, 0.28f, 1f));

            tex.Apply();
            return tex;
        }

        public static Texture2D CreateDecorationTexture(string slotKey, int width = 160, int height = 160)
        {
            var tex = CreateBlank(width, height);
            float cx = width * 0.5f;

            switch (slotKey)
            {
                case "fairy_lights":
                    // Dây đèn vàng ấm treo cong
                    int count = 7;
                    for (int x = 12; x < width - 12; x++)
                    {
                        float nx = (float)x / width;
                        float curveY = height * 0.72f - Mathf.Sin(nx * Mathf.PI) * (height * 0.28f);
                        DrawCircle(tex, x, curveY, 1.8f, new Color(0.25f, 0.20f, 0.18f, 1f));
                    }
                    for (int i = 0; i < count; i++)
                    {
                        float nx = (i + 0.8f) / (count + 0.6f);
                        float lx = nx * width;
                        float ly = height * 0.72f - Mathf.Sin(nx * Mathf.PI) * (height * 0.28f) - 10f;
                        DrawCircle(tex, lx, ly, 15f, new Color(1f, 0.80f, 0.35f, 0.28f));
                        DrawCircle(tex, lx, ly, 7f, new Color(1f, 0.90f, 0.55f, 1f));
                    }
                    break;

                case "plant":
                    // Chậu cây lá xanh ấm áp
                    FillRoundedRect(tex, (int)(cx - 28), 16, 56, 44, 10, new Color(0.76f, 0.44f, 0.28f, 1f));
                    FillRoundedRect(tex, (int)(cx - 32), 54, 64, 12, 5, new Color(0.84f, 0.52f, 0.34f, 1f));
                    DrawEllipse(tex, cx - 22f, 92f, 20f, 12f, new Color(0.26f, 0.56f, 0.32f, 1f));
                    DrawEllipse(tex, cx + 22f, 95f, 20f, 12f, new Color(0.32f, 0.64f, 0.38f, 1f));
                    DrawEllipse(tex, cx, 114f, 18f, 26f, new Color(0.36f, 0.70f, 0.42f, 1f));
                    DrawEllipse(tex, cx - 10f, 80f, 14f, 18f, new Color(0.42f, 0.76f, 0.46f, 1f));
                    break;

                case "cat":
                    // Chú mèo mướp cam cuộn tròn ngủ yên
                    DrawEllipse(tex, cx, 42f, 44f, 26f, new Color(0.92f, 0.64f, 0.34f, 1f));
                    DrawCircle(tex, cx - 22f, 56f, 20f, new Color(0.94f, 0.68f, 0.38f, 1f));
                    // Tai mèo
                    DrawCircle(tex, cx - 34f, 74f, 7f, new Color(0.88f, 0.56f, 0.28f, 1f));
                    DrawCircle(tex, cx - 12f, 75f, 7f, new Color(0.88f, 0.56f, 0.28f, 1f));
                    // Đuôi cong
                    DrawEllipse(tex, cx + 32f, 34f, 20f, 9f, new Color(0.84f, 0.54f, 0.26f, 1f));
                    // Mắt nhắm ngủ
                    FillRect(tex, (int)(cx - 30), 56, 7, 2, new Color(0.26f, 0.16f, 0.12f, 1f));
                    FillRect(tex, (int)(cx - 18), 56, 7, 2, new Color(0.26f, 0.16f, 0.12f, 1f));
                    break;

                case "lamp":
                    // Đèn bàn cổ điển ánh vàng
                    DrawCircle(tex, cx, 98f, 52f, new Color(1f, 0.78f, 0.36f, 0.20f));
                    FillRoundedRect(tex, (int)(cx - 22), 18, 44, 12, 5, new Color(0.38f, 0.26f, 0.18f, 1f));
                    FillRect(tex, (int)(cx - 4), 28, 8, 44, new Color(0.68f, 0.54f, 0.34f, 1f));
                    DrawEllipse(tex, cx, 92f, 38f, 24f, new Color(0.96f, 0.76f, 0.38f, 1f));
                    DrawEllipse(tex, cx, 88f, 30f, 16f, new Color(1f, 0.90f, 0.62f, 1f));
                    break;

                case "vinyl":
                    // Máy đĩa than cổ điển
                    FillRoundedRect(tex, 24, 24, width - 48, height - 48, 14, new Color(0.42f, 0.26f, 0.18f, 1f));
                    DrawCircle(tex, cx - 8f, height * 0.5f, 44f, new Color(0.12f, 0.12f, 0.14f, 1f));
                    DrawRing(tex, cx - 8f, height * 0.5f, 32f, 30f, new Color(0.24f, 0.24f, 0.28f, 1f));
                    DrawCircle(tex, cx - 8f, height * 0.5f, 13f, new Color(0.86f, 0.42f, 0.30f, 1f));
                    DrawCircle(tex, cx - 8f, height * 0.5f, 3.5f, new Color(0.94f, 0.90f, 0.82f, 1f));
                    FillRect(tex, (int)(cx + 38), (int)(height * 0.34f), 5, 42, new Color(0.82f, 0.78f, 0.72f, 1f));
                    break;

                default: // painting
                    // Tranh treo tường khung gỗ
                    FillRoundedRect(tex, 22, 28, width - 44, height - 56, 8, new Color(0.46f, 0.30f, 0.20f, 1f));
                    FillRoundedRect(tex, 32, 38, width - 64, height - 76, 4, new Color(0.18f, 0.26f, 0.40f, 1f));
                    DrawCircle(tex, cx + 18f, height * 0.62f, 14f, new Color(0.98f, 0.86f, 0.55f, 1f));
                    DrawEllipse(tex, cx - 10f, height * 0.40f, 32f, 16f, new Color(0.12f, 0.18f, 0.28f, 1f));
                    break;
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateBlank(int width, int height)
        {
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            Color[] clear = new Color[width * height];
            tex.SetPixels(clear);
            return tex;
        }

        private static void BlendPixel(Texture2D tex, int x, int y, Color src)
        {
            if (x < 0 || y < 0 || x >= tex.width || y >= tex.height || src.a <= 0.001f)
                return;

            Color dst = tex.GetPixel(x, y);
            float outA = src.a + dst.a * (1f - src.a);
            if (outA <= 0.0001f) return;

            Color outCol = (src * src.a + dst * dst.a * (1f - src.a)) / outA;
            outCol.a = outA;
            tex.SetPixel(x, y, outCol);
        }

        private static void FillRect(Texture2D tex, int x, int y, int w, int h, Color color)
        {
            int xMax = Mathf.Min(tex.width, x + w);
            int yMax = Mathf.Min(tex.height, y + h);
            for (int py = Mathf.Max(0, y); py < yMax; py++)
            {
                for (int px = Mathf.Max(0, x); px < xMax; px++)
                {
                    BlendPixel(tex, px, py, color);
                }
            }
        }

        private static void FillRoundedRect(Texture2D tex, int x, int y, int w, int h, int radius, Color color)
        {
            int r = Mathf.Min(radius, Mathf.Min(w, h) / 2);
            for (int py = y; py < y + h; py++)
            {
                for (int px = x; px < x + w; px++)
                {
                    float dx = 0f;
                    float dy = 0f;
                    if (px < x + r) dx = (x + r) - (px + 0.5f);
                    else if (px >= x + w - r) dx = (px + 0.5f) - (x + w - r);

                    if (py < y + r) dy = (y + r) - (py + 0.5f);
                    else if (py >= y + h - r) dy = (py + 0.5f) - (y + h - r);

                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(r - dist + 0.75f);
                    if (alpha > 0f)
                    {
                        Color c = color;
                        c.a *= alpha;
                        BlendPixel(tex, px, py, c);
                    }
                }
            }
        }

        private static void DrawCircle(Texture2D tex, float cx, float cy, float radius, Color color)
        {
            int minX = Mathf.Max(0, Mathf.FloorToInt(cx - radius - 2));
            int maxX = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + radius + 2));
            int minY = Mathf.Max(0, Mathf.FloorToInt(cy - radius - 2));
            int maxY = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + radius + 2));

            for (int py = minY; py <= maxY; py++)
            {
                for (int px = minX; px <= maxX; px++)
                {
                    float dx = (px + 0.5f) - cx;
                    float dy = (py + 0.5f) - cy;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(radius - dist + 0.75f);
                    if (alpha > 0f)
                    {
                        Color c = color;
                        c.a *= alpha;
                        BlendPixel(tex, px, py, c);
                    }
                }
            }
        }

        private static void DrawRing(Texture2D tex, float cx, float cy, float outerR, float innerR, Color color)
        {
            int minX = Mathf.Max(0, Mathf.FloorToInt(cx - outerR - 2));
            int maxX = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + outerR + 2));
            int minY = Mathf.Max(0, Mathf.FloorToInt(cy - outerR - 2));
            int maxY = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + outerR + 2));

            for (int py = minY; py <= maxY; py++)
            {
                for (int px = minX; px <= maxX; px++)
                {
                    float dx = (px + 0.5f) - cx;
                    float dy = (py + 0.5f) - cy;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float outerA = Mathf.Clamp01(outerR - dist + 0.75f);
                    float innerA = Mathf.Clamp01(dist - innerR + 0.75f);
                    float alpha = Mathf.Min(outerA, innerA);
                    if (alpha > 0f)
                    {
                        Color c = color;
                        c.a *= alpha;
                        BlendPixel(tex, px, py, c);
                    }
                }
            }
        }

        private static void DrawEllipse(Texture2D tex, float cx, float cy, float rx, float ry, Color color)
        {
            int minX = Mathf.Max(0, Mathf.FloorToInt(cx - rx - 2));
            int maxX = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + rx + 2));
            int minY = Mathf.Max(0, Mathf.FloorToInt(cy - ry - 2));
            int maxY = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + ry + 2));

            for (int py = minY; py <= maxY; py++)
            {
                for (int px = minX; px <= maxX; px++)
                {
                    float nx = ((px + 0.5f) - cx) / Mathf.Max(0.01f, rx);
                    float ny = ((py + 0.5f) - cy) / Mathf.Max(0.01f, ry);
                    float d = Mathf.Sqrt(nx * nx + ny * ny);
                    float alpha = Mathf.Clamp01((1f - d) * Mathf.Min(rx, ry) + 0.75f);
                    if (alpha > 0f)
                    {
                        Color c = color;
                        c.a *= alpha;
                        BlendPixel(tex, px, py, c);
                    }
                }
            }
        }

        private static void DrawSmile(Texture2D tex, float cx, float cy, float width, Color color)
        {
            for (float dx = -width; dx <= width; dx += 0.5f)
            {
                float norm = dx / width;
                float dy = (norm * norm - 1f) * 4.5f;
                DrawCircle(tex, cx + dx, cy + dy, 1.8f, color);
            }
        }
    }
}
