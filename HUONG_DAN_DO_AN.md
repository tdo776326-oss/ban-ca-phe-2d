# Quán Trà Đêm Mưa — Đồ án Game 2D Unity

Game mô phỏng pha chế đồ uống nhẹ nhàng (phong cách *Coffee Talk* rút gọn) chạy trên **Unity 6 (6000.6.7f1)**, sử dụng **2D URP**, **uGUI**, **New Input System**, **ScriptableObject**, và **JSON Save/Load**.

---

## 1. Hướng dẫn chạy game nhanh trong Unity

1. Quay lại cửa sổ **Unity Editor** đang mở dự án `Do-an-Do-Thao` (Unity sẽ tự động biên dịch script và chạy `RainyCafeProjectBuilder` ở lần nạp đầu tiên).
2. Nếu chưa thấy scene mở sẵn, trên thanh menu Unity chọn:
   - `Rainy Cafe -> 1. Build Full Project (Art + SO + Scene)` (tạo toàn bộ sprite PNG, ScriptableObject, scene `RainyCafe.unity` và thêm vào Build Settings).
   - Hoặc `Rainy Cafe -> 2. Open RainyCafe Scene`.
3. Nhấn nút **Play (▶)** trong Unity Editor để trải nghiệm ngay.

---

## 2. Cấu trúc thư mục dự án

```text
Assets/_Project/
├── Art/                     # Sprite PNG được sinh tự động (UI, cửa sổ mưa, cốc, 8 nguyên liệu, 5 khách, 6 trang trí)
├── Scenes/
│   └── RainyCafe.unity      # Scene chính đã được dựng và gắn đầy đủ tham chiếu
├── ScriptableObjects/
│   ├── CafeDatabase.asset   # Cơ sở dữ liệu tổng hợp
│   ├── Ingredients/         # 8 IngredientData
│   ├── Recipes/             # 8 RecipeData
│   ├── Customers/           # 5 CustomerData (mỗi khách có 2 câu chuyện ghé quán)
│   └── Decorations/         # 6 DecorationData
└── Scripts/
    ├── Data/                # ScriptableObject & SaveData
    ├── Core/                # GameManager (State Machine), SaveSystem (JSON), AudioManager (nhạc lo-fi + tiếng mưa)
    ├── Gameplay/            # BrewingSystem, DialogueSystem (typewriter), CustomerManager, DecorationManager
    ├── UI/                  # HUD, quầy pha chế (bấm & kéo-thả), sổ tay, cửa hàng, cài đặt, hiệu ứng mưa
    └── Editor/              # RainyCafeProjectBuilder (Menu tạo dữ liệu & scene tự động)
```

---

## 3. Điểm nhấn kỹ thuật phục vụ bảo vệ đồ án

- **Kiến trúc hướng dữ liệu (Data-Driven với ScriptableObject):** Tách hoàn toàn dữ liệu công thức (`RecipeData`), nguyên liệu (`IngredientData`), khách hàng/hội thoại (`CustomerData`) và vật phẩm trang trí (`DecorationData`) khỏi code logic; giảng viên hoặc sinh viên có thể thêm món mới ngay trong Inspector mà không cần sửa code.
- **State Machine rõ ràng (`GameState`):** `Title -> CustomerArriving -> DialogueIntro -> Brewing -> DialogueReaction -> NightSummary`.
- **Event-Driven UI:** Các hệ thống `BrewingSystem`, `DialogueSystem`, `DecorationManager`, `GameManager` phát sự kiện C# (`event Action`), giúp UI cập nhật tách biệt, không phụ thuộc chéo.
- **Lưu/Tải tiến độ bằng JSON (`SaveSystem`):** Tự động lưu số đêm, xu, công thức đã mở khóa, đồ trang trí đã mua/đang bật và mức âm lượng vào `Application.persistentDataPath/rainy_cafe_save.json`.
- **Tương tác kép (Dual Input):** Hỗ trợ cả **Bấm chọn** và **Kéo-thả (Drag & Drop)** nguyên liệu vào cốc (`IDropHandler`, `IBeginDragHandler`), cùng phím tắt `Space`/`Enter` (qua thoại) và `Esc` (mở Cài đặt) theo chuẩn **Unity New Input System**.
- **Âm thanh & Hiệu ứng 2D tự chủ:** Có sẵn bộ tạo nhạc nền lo-fi, tiếng mưa rơi, SFX pha chế và bộ tạo hình ảnh 2D PNG; đồng thời hỗ trợ kéo thả file `.png`/`.wav`/`.mp3` tùy chỉnh đè lên bất kỳ lúc nào.

---

## 4. Cách tùy biến thêm nội dung

- **Thay hình vẽ tự vẽ / tải từ itch.io:** Kéo file PNG vào `Assets/_Project/Art/...` rồi gán lại vào trường `Icon` / `Portrait` / `Sprite` trong từng `.asset` tại `Assets/_Project/ScriptableObjects/`.
- **Thay nhạc nền hoặc tiếng mưa:** Chọn GameObject `Managers` trong scene `RainyCafe.unity` -> thành phần `AudioManager` -> kéo thả `AudioClip` vào `Custom Music Clip` hoặc `Custom Rain Clip`.
- **Thêm công thức / khách hàng mới:** Chuột phải trong Project -> `Create -> Rainy Cafe -> Recipe / Customer`, sau đó kéo `.asset` vừa tạo vào danh sách trong `CafeDatabase.asset`.
