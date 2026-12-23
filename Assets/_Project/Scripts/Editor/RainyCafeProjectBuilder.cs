using System;
using System.Collections.Generic;
using System.IO;
using RainyCafe.Core;
using RainyCafe.Data;
using RainyCafe.Gameplay;
using RainyCafe.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RainyCafe.Editor
{
    /// <summary>
    /// Tự động khởi tạo toàn bộ sprite 2D, ScriptableObject, Scene RainyCafe.unity và Build Settings.
    /// </summary>
    [InitializeOnLoad]
    public static class RainyCafeProjectBuilder
    {
        private const string RootFolder = "Assets/_Project";
        private const string ArtFolder = RootFolder + "/Art";
        private const string SoFolder = RootFolder + "/ScriptableObjects";
        private const string ScenesFolder = RootFolder + "/Scenes";
        private const string ScenePath = ScenesFolder + "/RainyCafe.unity";
        private const string DatabasePath = SoFolder + "/CafeDatabase.asset";
        private const string SessionKey = "RainyCafe_AutoBuilt_v1";

        static RainyCafeProjectBuilder()
        {
            if (Application.isPlaying) return;
            if (SessionState.GetBool(SessionKey, false)) return;

            SessionState.SetBool(SessionKey, true);
            if (!File.Exists(DatabasePath) || !File.Exists(ScenePath))
            {
                EditorApplication.delayCall += () =>
                {
                    if (!EditorApplication.isPlayingOrWillChangePlaymode)
                    {
                        BuildFullProject(openSceneIfSafe: true);
                    }
                };
            }
        }

        [MenuItem("Rainy Cafe/1. Build Full Project (Art + SO + Scene)")]
        public static void BuildFromMenu()
        {
            BuildFullProject(openSceneIfSafe: true);
        }

        [MenuItem("Rainy Cafe/2. Open RainyCafe Scene")]
        public static void OpenMainScene()
        {
            if (!File.Exists(ScenePath))
            {
                BuildFullProject(openSceneIfSafe: true);
                return;
            }
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        [MenuItem("Rainy Cafe/3. Reset Save File")]
        public static void ResetSaveFile()
        {
            string path = Path.Combine(Application.persistentDataPath, "rainy_cafe_save.json");
            if (File.Exists(path))
            {
                File.Delete(path);
                Debug.Log($"[RainyCafe] Đã xóa file lưu tại: {path}");
            }
            else
            {
                Debug.Log("[RainyCafe] Chưa có file lưu nào để xóa.");
            }
        }

        public static void BuildFullProject(bool openSceneIfSafe)
        {
            EnsureDirectories();
            var sprites = GenerateAndImportAllSprites();
            var database = GenerateAllScriptableObjects(sprites);
            BuildRainyCafeScene(database, sprites, openSceneIfSafe);
            EnsureSceneInBuildSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[RainyCafe] Hoàn tất khởi tạo dự án Quán Trà Đêm Mưa! Hãy mở Assets/_Project/Scenes/RainyCafe.unity và nhấn Play.");
        }

        private class GeneratedSprites
        {
            public Sprite RoundedPanel;
            public Sprite SoftCircle;
            public Sprite WindowSky;
            public Sprite CupBody;
            public Sprite CupFill;
            public readonly Dictionary<string, Sprite> Ingredients = new Dictionary<string, Sprite>();
            public readonly Dictionary<string, Sprite> Customers = new Dictionary<string, Sprite>();
            public readonly Dictionary<string, Sprite> Decorations = new Dictionary<string, Sprite>();
        }

        private static void EnsureDirectories()
        {
            string[] dirs =
            {
                RootFolder,
                ArtFolder,
                ArtFolder + "/UI",
                ArtFolder + "/Background",
                ArtFolder + "/Cup",
                ArtFolder + "/Ingredients",
                ArtFolder + "/Customers",
                ArtFolder + "/Decorations",
                SoFolder,
                SoFolder + "/Ingredients",
                SoFolder + "/Recipes",
                SoFolder + "/Customers",
                SoFolder + "/Decorations",
                ScenesFolder
            };

            for (int i = 0; i < dirs.Length; i++)
            {
                if (!Directory.Exists(dirs[i]))
                {
                    Directory.CreateDirectory(dirs[i]);
                }
            }
        }

        private static GeneratedSprites GenerateAndImportAllSprites()
        {
            var pendingImports = new List<(string path, Vector4 border)>();

            string panelPath = SavePng(ArtFolder + "/UI/RoundedPanel.png", SpriteTextureGenerator.CreateRoundedPanelTexture(128, 128, 22));
            pendingImports.Add((panelPath, new Vector4(24, 24, 24, 24)));

            string circlePath = SavePng(ArtFolder + "/UI/SoftCircle.png", SpriteTextureGenerator.CreateSoftCircleTexture(64));
            pendingImports.Add((circlePath, Vector4.zero));

            string windowPath = SavePng(ArtFolder + "/Background/RainyWindowSky.png", SpriteTextureGenerator.CreateWindowSkyTexture(512, 320));
            pendingImports.Add((windowPath, Vector4.zero));

            string cupBodyPath = SavePng(ArtFolder + "/Cup/CupBody.png", SpriteTextureGenerator.CreateCupBodyTexture(192));
            pendingImports.Add((cupBodyPath, Vector4.zero));

            string cupFillPath = SavePng(ArtFolder + "/Cup/CupFill.png", SpriteTextureGenerator.CreateCupFillTexture(192));
            pendingImports.Add((cupFillPath, Vector4.zero));

            string[] ingIds = { "black_tea", "matcha", "espresso", "milk", "pearls", "honey", "lemon", "ice" };
            var ingPaths = new Dictionary<string, string>();
            for (int i = 0; i < ingIds.Length; i++)
            {
                string id = ingIds[i];
                string p = SavePng($"{ArtFolder}/Ingredients/ing_{id}.png", SpriteTextureGenerator.CreateIngredientTexture(id, 96));
                ingPaths[id] = p;
                pendingImports.Add((p, Vector4.zero));
            }

            string[] custIds = { "minh", "linh", "hung", "vy", "lan" };
            var custPaths = new Dictionary<string, string>();
            for (int i = 0; i < custIds.Length; i++)
            {
                string id = custIds[i];
                string p = SavePng($"{ArtFolder}/Customers/cust_{id}.png", SpriteTextureGenerator.CreateCustomerPortraitTexture(id, 256, 280));
                custPaths[id] = p;
                pendingImports.Add((p, Vector4.zero));
            }

            string[] decoIds = { "fairy_lights", "plant", "cat", "lamp", "vinyl", "painting" };
            var decoPaths = new Dictionary<string, string>();
            for (int i = 0; i < decoIds.Length; i++)
            {
                string id = decoIds[i];
                int w = id == "fairy_lights" ? 480 : 160;
                int h = id == "fairy_lights" ? 96 : 160;
                string p = SavePng($"{ArtFolder}/Decorations/deco_{id}.png", SpriteTextureGenerator.CreateDecorationTexture(id, w, h));
                decoPaths[id] = p;
                pendingImports.Add((p, Vector4.zero));
            }

            AssetDatabase.Refresh();

            for (int i = 0; i < pendingImports.Count; i++)
            {
                ConfigureSpriteImporter(pendingImports[i].path, pendingImports[i].border);
            }

            var result = new GeneratedSprites
            {
                RoundedPanel = AssetDatabase.LoadAssetAtPath<Sprite>(panelPath),
                SoftCircle = AssetDatabase.LoadAssetAtPath<Sprite>(circlePath),
                WindowSky = AssetDatabase.LoadAssetAtPath<Sprite>(windowPath),
                CupBody = AssetDatabase.LoadAssetAtPath<Sprite>(cupBodyPath),
                CupFill = AssetDatabase.LoadAssetAtPath<Sprite>(cupFillPath)
            };

            foreach (var kv in ingPaths) result.Ingredients[kv.Key] = AssetDatabase.LoadAssetAtPath<Sprite>(kv.Value);
            foreach (var kv in custPaths) result.Customers[kv.Key] = AssetDatabase.LoadAssetAtPath<Sprite>(kv.Value);
            foreach (var kv in decoPaths) result.Decorations[kv.Key] = AssetDatabase.LoadAssetAtPath<Sprite>(kv.Value);

            return result;
        }

        private static string SavePng(string assetPath, Texture2D tex)
        {
            byte[] png = ImageConversion.EncodeToPNG(tex);
            File.WriteAllBytes(assetPath, png);
            UnityEngine.Object.DestroyImmediate(tex);
            return assetPath;
        }

        private static void ConfigureSpriteImporter(string assetPath, Vector4 border)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) return;

            bool dirty = false;
            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                dirty = true;
            }
            if (importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.spriteImportMode = SpriteImportMode.Single;
                dirty = true;
            }
            if (importer.filterMode != FilterMode.Bilinear)
            {
                importer.filterMode = FilterMode.Bilinear;
                dirty = true;
            }
            if (importer.mipmapEnabled)
            {
                importer.mipmapEnabled = false;
                dirty = true;
            }
            if (border != Vector4.zero && importer.spriteBorder != border)
            {
                importer.spriteBorder = border;
                dirty = true;
            }

            if (dirty)
            {
                EditorUtility.SetDirty(importer);
                importer.SaveAndReimport();
            }
        }

        private static CafeDatabase GenerateAllScriptableObjects(GeneratedSprites sprites)
        {
            // 1. Nguyên liệu
            var ingMap = new Dictionary<string, IngredientData>
            {
                ["black_tea"] = CreateOrUpdateIngredient("black_tea", "Trà Đen", IngredientCategory.Base, new Color(0.62f, 0.28f, 0.14f, 1f), sprites.Ingredients["black_tea"], "Hồng trà ủ ấm hương gỗ dịu."),
                ["matcha"] = CreateOrUpdateIngredient("matcha", "Bột Matcha", IngredientCategory.Base, new Color(0.35f, 0.66f, 0.34f, 1f), sprites.Ingredients["matcha"], "Trà xanh Uji thanh mát, hậu ngọt."),
                ["espresso"] = CreateOrUpdateIngredient("espresso", "Espresso", IngredientCategory.Base, new Color(0.28f, 0.16f, 0.10f, 1f), sprites.Ingredients["espresso"], "Cà phê rang đậm vừa, thơm nức."),
                ["milk"] = CreateOrUpdateIngredient("milk", "Sữa Tươi", IngredientCategory.Base, new Color(0.95f, 0.92f, 0.86f, 1f), sprites.Ingredients["milk"], "Sữa tươi béo nhẹ làm dịu vị trà cà phê."),
                ["pearls"] = CreateOrUpdateIngredient("pearls", "Trân Châu", IngredientCategory.Topping, new Color(0.26f, 0.16f, 0.12f, 1f), sprites.Ingredients["pearls"], "Trân châu đường đen dẻo mềm."),
                ["honey"] = CreateOrUpdateIngredient("honey", "Mật Ong", IngredientCategory.Topping, new Color(0.96f, 0.72f, 0.20f, 1f), sprites.Ingredients["honey"], "Mật ong hoa nhãn ngọt thanh ấm cổ."),
                ["lemon"] = CreateOrUpdateIngredient("lemon", "Chanh Vàng", IngredientCategory.Topping, new Color(0.95f, 0.86f, 0.28f, 1f), sprites.Ingredients["lemon"], "Vài lát chanh vàng tươi thơm dịu."),
                ["ice"] = CreateOrUpdateIngredient("ice", "Đá Viên", IngredientCategory.Topping, new Color(0.75f, 0.90f, 0.98f, 1f), sprites.Ingredients["ice"], "Đá viên mát lạnh cho người thích uống lạnh.")
            };

            // 2. Công thức (8 món)
            var recipeMap = new Dictionary<string, RecipeData>
            {
                ["milk_tea_pearls"] = CreateOrUpdateRecipe("milk_tea_pearls", "Trà Sữa Trân Châu", "Vị trà đen thơm quyện sữa tươi và trân châu đường đen dẻo mềm.", "Trà Đen + Sữa Tươi + Trân Châu",
                    new[] { ingMap["black_tea"], ingMap["milk"], ingMap["pearls"] }, new Color(0.76f, 0.56f, 0.38f, 1f), false, 35),

                ["matcha_latte"] = CreateOrUpdateRecipe("matcha_latte", "Matcha Latte Ấm", "Trà xanh matcha đánh mịn cùng sữa ấm và chút mật ong ngọt dịu.", "Bột Matcha + Sữa Tươi + Mật Ong",
                    new[] { ingMap["matcha"], ingMap["milk"], ingMap["honey"] }, new Color(0.54f, 0.78f, 0.48f, 1f), false, 38),

                ["iced_matcha"] = CreateOrUpdateRecipe("iced_matcha", "Matcha Sữa Đá", "Ly matcha xanh mát hòa cùng sữa tươi và đá viên.", "Bột Matcha + Sữa Tươi + Đá Viên",
                    new[] { ingMap["matcha"], ingMap["milk"], ingMap["ice"] }, new Color(0.58f, 0.83f, 0.56f, 1f), true, 38),

                ["iced_latte"] = CreateOrUpdateRecipe("iced_latte", "Cà Phê Sữa Đá", "Espresso đậm đà pha cùng sữa tươi béo nhẹ và đá viên.", "Espresso + Sữa Tươi + Đá Viên",
                    new[] { ingMap["espresso"], ingMap["milk"], ingMap["ice"] }, new Color(0.64f, 0.45f, 0.30f, 1f), true, 36),

                ["honey_latte"] = CreateOrUpdateRecipe("honey_latte", "Latte Mật Ong", "Espresso ấm áp hòa quyện sữa tươi và mật ong vàng óng.", "Espresso + Sữa Tươi + Mật Ong",
                    new[] { ingMap["espresso"], ingMap["milk"], ingMap["honey"] }, new Color(0.72f, 0.50f, 0.30f, 1f), false, 40),

                ["honey_lemon_tea"] = CreateOrUpdateRecipe("honey_lemon_tea", "Trà Chanh Mật Ong", "Hồng trà ấm nhẹ nhàng cùng lát chanh vàng và mật ong dịu cổ.", "Trà Đen + Chanh Vàng + Mật Ong",
                    new[] { ingMap["black_tea"], ingMap["lemon"], ingMap["honey"] }, new Color(0.86f, 0.54f, 0.22f, 1f), false, 34),

                ["iced_lemon_tea"] = CreateOrUpdateRecipe("iced_lemon_tea", "Trà Chanh Mát Lạnh", "Hồng trà thanh mát kết hợp chanh vàng và đá viên.", "Trà Đen + Chanh Vàng + Đá Viên",
                    new[] { ingMap["black_tea"], ingMap["lemon"], ingMap["ice"] }, new Color(0.84f, 0.62f, 0.26f, 1f), true, 32),

                ["boba_coffee"] = CreateOrUpdateRecipe("boba_coffee", "Cà Phê Sữa Trân Châu", "Cà phê Espresso béo thơm kết hợp sữa tươi và trân châu.", "Espresso + Sữa Tươi + Trân Châu",
                    new[] { ingMap["espresso"], ingMap["milk"], ingMap["pearls"] }, new Color(0.52f, 0.34f, 0.22f, 1f), false, 42)
            };

            // 3. Khách hàng (5 nhân vật, mỗi nhân vật 2 câu chuyện ghé quán)
            var customers = new List<CustomerData>
            {
                CreateOrUpdateCustomer("minh", "Minh", "Lập trình viên làm việc khuya", new Color(0.48f, 0.72f, 0.94f, 1f), sprites.Customers["minh"], new List<CustomerData.CustomerVisitStory>
                {
                    new CustomerData.CustomerVisitStory
                    {
                        orderedRecipe = recipeMap["iced_latte"],
                        orderSummaryHint = "Espresso + Sữa Tươi + Đá Viên",
                        introLines = new[]
                        {
                            "Chào bạn, ngoài kia mưa rào bất chợt làm mình ướt hết cả ống quần.",
                            "Hôm nay chạy deadline hơi căng, nhưng bước vào quán nghe tiếng mưa rơi nhẹ thấy dễ thở hẳn.",
                            "Cho mình một ly Cà Phê Sữa Đá tỉnh táo nhẹ nhàng nhé!"
                        },
                        perfectReactionLines = new[]
                        {
                            "Đúng vị Cà Phê Sữa Đá mình thích luôn! Không quá gắt mà vẫn đủ tỉnh táo.",
                            "Cảm ơn bạn nhé, ngồi nghe nhạc lo-fi ở góc quán thế này thật bình yên."
                        },
                        gentleMissLines = new[]
                        {
                            "Ồ, hương vị này hơi lạ so với Cà Phê Sữa Đá mình hay uống, nhưng vẫn dễ chịu lắm. Cảm ơn bạn!"
                        },
                        baseTip = 12
                    },
                    new CustomerData.CustomerVisitStory
                    {
                        orderedRecipe = recipeMap["boba_coffee"],
                        orderSummaryHint = "Espresso + Sữa Tươi + Trân Châu",
                        introLines = new[]
                        {
                            "Tối nay lại ghé quán quen. Dự án vừa hoàn thành bản thử nghiệm đầu tiên rồi!",
                            "Mình muốn tự thưởng một ly Cà Phê Sữa Trân Châu để nhâm nhi chậm rãi."
                        },
                        perfectReactionLines = new[]
                        {
                            "Trân châu dẻo mềm quyện với cà phê sữa thơm nức. Cảm giác như mọi mệt mỏi tan biến hết!"
                        },
                        gentleMissLines = new[]
                        {
                            "Tuy chưa đúng món Cà Phê Sữa Trân Châu lắm nhưng uống vẫn rất ổn. Cảm ơn bạn đã pha giúp mình!"
                        },
                        baseTip = 15
                    }
                }),

                CreateOrUpdateCustomer("linh", "Linh", "Họa sĩ vẽ minh họa sách", new Color(0.94f, 0.62f, 0.56f, 1f), sprites.Customers["linh"], new List<CustomerData.CustomerVisitStory>
                {
                    new CustomerData.CustomerVisitStory
                    {
                        orderedRecipe = recipeMap["milk_tea_pearls"],
                        orderSummaryHint = "Trà Đen + Sữa Tươi + Trân Châu",
                        introLines = new[]
                        {
                            "Tiếng chuông cửa quán bạn nghe dễ thương thật đấy.",
                            "Mình vừa hoàn thành mấy trang phác thảo cho cuốn truyện thiếu nhi về đêm mưa.",
                            "Pha giúp mình một ly Trà Sữa Trân Châu ngọt ngào để lấy cảm hứng nhé!"
                        },
                        perfectReactionLines = new[]
                        {
                            "Ôi ngon quá! Màu trà sữa ấm áp y như bảng màu mình đang vẽ vậy.",
                            "Chắc chắn tối nay mình sẽ vẽ xong trang bìa luôn."
                        },
                        gentleMissLines = new[]
                        {
                            "Hương vị này hơi khác Trà Sữa Trân Châu một chút, nhưng ấm áp lắm. Cảm ơn bạn nha!"
                        },
                        baseTip = 13
                    },
                    new CustomerData.CustomerVisitStory
                    {
                        orderedRecipe = recipeMap["matcha_latte"],
                        orderSummaryHint = "Bột Matcha + Sữa Tươi + Mật Ong",
                        introLines = new[]
                        {
                            "Mưa đêm nay rơi đều quá, nhìn qua cửa kính quán mà ngỡ như bức tranh màu nước.",
                            "Bạn cho mình một ly Matcha Latte Ấm có chút mật ong nhé!"
                        },
                        perfectReactionLines = new[]
                        {
                            "Mùi matcha thơm dịu quyện mật ong, uống một ngụm mà ấm cả hai bàn tay!"
                        },
                        gentleMissLines = new[]
                        {
                            "Tuy không hẳn là Matcha Latte Ấm mình nghĩ, nhưng ngồi đây thưởng thức vẫn rất thích."
                        },
                        baseTip = 14
                    }
                }),

                CreateOrUpdateCustomer("hung", "Chú Hùng", "Nhạc công guitar acoustic", new Color(0.92f, 0.72f, 0.42f, 1f), sprites.Customers["hung"], new List<CustomerData.CustomerVisitStory>
                {
                    new CustomerData.CustomerVisitStory
                    {
                        orderedRecipe = recipeMap["honey_lemon_tea"],
                        orderSummaryHint = "Trà Đen + Chanh Vàng + Mật Ong",
                        introLines = new[]
                        {
                            "Chào cháu, chú vừa đi diễn ở phòng trà nhỏ cuối phố về.",
                            "Hát mấy bài liền dưới trời ẩm mưa nên cổ họng hơi khàn một chút.",
                            "Cháu pha giúp chú một ly Trà Chanh Mật Ong ấm nhé."
                        },
                        perfectReactionLines = new[]
                        {
                            "Chà, trà ấm thơm, vị chanh và mật ong dịu cổ họng ngay lập tức!",
                            "Quán nhỏ của cháu có cái không khí khiến người ta muốn ngồi mãi không về."
                        },
                        gentleMissLines = new[]
                        {
                            "Cảm ơn cháu nhé, tuy chưa phải Trà Chanh Mật Ong nhưng tấm lòng người pha rất ấm."
                        },
                        baseTip = 14
                    },
                    new CustomerData.CustomerVisitStory
                    {
                        orderedRecipe = recipeMap["honey_latte"],
                        orderSummaryHint = "Espresso + Sữa Tươi + Mật Ong",
                        introLines = new[]
                        {
                            "Tối nay mưa rơi tí tách đều nhịp như tiếng metronome vậy.",
                            "Chú muốn thử một ly Latte Mật Ong ấm áp trước khi về soạn nốt bản nhạc mới."
                        },
                        perfectReactionLines = new[]
                        {
                            "Tuyệt vời! Vị béo của sữa và ngọt thanh của mật ong rất hợp với đêm mưa này."
                        },
                        gentleMissLines = new[]
                        {
                            "Hương vị hơi khác Latte Mật Ong chút xíu, nhưng vẫn dễ uống lắm cháu ạ."
                        },
                        baseTip = 15
                    }
                }),

                CreateOrUpdateCustomer("vy", "Vy", "Sinh viên năm cuối ngành Văn", new Color(0.58f, 0.86f, 0.68f, 1f), sprites.Customers["vy"], new List<CustomerData.CustomerVisitStory>
                {
                    new CustomerData.CustomerVisitStory
                    {
                        orderedRecipe = recipeMap["iced_matcha"],
                        orderSummaryHint = "Bột Matcha + Sữa Tươi + Đá Viên",
                        introLines = new[]
                        {
                            "Chào quán ạ! Em vừa rời thư viện khi trời bắt đầu đổ mưa.",
                            "Tuy ngoài trời mát nhưng em vẫn mê đồ lạnh. Cho em một ly Matcha Sữa Đá nhé!"
                        },
                        perfectReactionLines = new[]
                        {
                            "Woa, ly Matcha Sữa Đá xanh mướt và mát lạnh đúng ý em luôn!",
                            "Ngồi đọc tiếp vài chương tiểu thuyết ở đây chắc hết sẩy."
                        },
                        gentleMissLines = new[]
                        {
                            "Dạ hơi khác Matcha Sữa Đá một chút nhưng cũng ngon lắm ạ, em cảm ơn!"
                        },
                        baseTip = 12
                    },
                    new CustomerData.CustomerVisitStory
                    {
                        orderedRecipe = recipeMap["iced_lemon_tea"],
                        orderSummaryHint = "Trà Đen + Chanh Vàng + Đá Viên",
                        introLines = new[]
                        {
                            "Hôm nay em vừa nộp xong đề cương khóa luận nên nhẹ nhõm ghê.",
                            "Pha cho em một ly Trà Chanh Mát Lạnh để ăn mừng nhỏ nha!"
                        },
                        perfectReactionLines = new[]
                        {
                            "Chua ngọt thanh mát đúng chuẩn Trà Chanh Mát Lạnh! Cảm ơn anh/chị chủ quán nhiều!"
                        },
                        gentleMissLines = new[]
                        {
                            "Vị này hơi lạ với Trà Chanh Mát Lạnh nhưng uống vẫn vui lắm ạ!"
                        },
                        baseTip = 13
                    }
                }),

                CreateOrUpdateCustomer("lan", "Bà Lan", "Bà chủ tiệm hoa về hưu", new Color(0.84f, 0.70f, 0.94f, 1f), sprites.Customers["lan"], new List<CustomerData.CustomerVisitStory>
                {
                    new CustomerData.CustomerVisitStory
                    {
                        orderedRecipe = recipeMap["matcha_latte"],
                        orderSummaryHint = "Bột Matcha + Sữa Tươi + Mật Ong",
                        introLines = new[]
                        {
                            "Cháu ơi, tối mưa gió thế này quán vẫn sáng đèn ấm cúng quá.",
                            "Mùi đất ẩm sau mưa làm bà nhớ khu vườn nhỏ ngày xưa.",
                            "Pha cho bà một ly Matcha Latte Ấm có mật ong cho dễ ngủ nhé cháu."
                        },
                        perfectReactionLines = new[]
                        {
                            "Ngọt thanh, thơm mùi trà xanh dễ chịu quá cháu ạ.",
                            "Giữ gìn quán nhỏ thật ấm áp thế này nhé!"
                        },
                        gentleMissLines = new[]
                        {
                            "Cảm ơn cháu nhiều, dù chưa đúng món bà gọi nhưng vẫn rất ấm lòng."
                        },
                        baseTip = 15
                    },
                    new CustomerData.CustomerVisitStory
                    {
                        orderedRecipe = recipeMap["honey_lemon_tea"],
                        orderSummaryHint = "Trà Đen + Chanh Vàng + Mật Ong",
                        introLines = new[]
                        {
                            "Đêm nay bà ghé nghe tiếng mưa rơi cùng tụi trẻ cho vui cửa vui nhà.",
                            "Cho bà một tách Trà Chanh Mật Ong ấm nhé cháu."
                        },
                        perfectReactionLines = new[]
                        {
                            "Ấm áp tròn vị lắm cháu ạ! Chúc quán đêm nay thật đắt khách."
                        },
                        gentleMissLines = new[]
                        {
                            "Không sao đâu cháu, ngồi ngắm mưa thế này đã thấy vui rồi."
                        },
                        baseTip = 15
                    }
                })
            };

            // 4. Đồ trang trí quán (6 món)
            var decorations = new List<DecorationData>
            {
                CreateOrUpdateDecoration("fairy_lights", "Dây Đèn Vàng Ấm", "Treo ngang trần quán tạo ánh sáng vàng lung linh.", 45, 3, "fairy_lights", sprites.Decorations["fairy_lights"]),
                CreateOrUpdateDecoration("plant", "Chậu Cây Monstera", "Mang sắc xanh tươi mát đặt bên bệ cửa sổ.", 55, 4, "plant", sprites.Decorations["plant"]),
                CreateOrUpdateDecoration("lamp", "Đèn Bàn Hổ Phách", "Ánh đèn đọc sách dịu nhẹ cho góc bàn gỗ.", 65, 5, "lamp", sprites.Decorations["lamp"]),
                CreateOrUpdateDecoration("painting", "Tranh Đêm Mưa", "Bức tranh nhỏ về con phố đêm ánh đèn.", 70, 5, "painting", sprites.Decorations["painting"]),
                CreateOrUpdateDecoration("cat", "Mèo Mướp Ngủ Gật", "Chú mèo cam cuộn tròn ngủ yên trên góc quầy.", 80, 6, "cat", sprites.Decorations["cat"]),
                CreateOrUpdateDecoration("vinyl", "Máy Đĩa Than Cổ", "Phát những giai điệu lo-fi ấm áp suốt đêm.", 95, 7, "vinyl", sprites.Decorations["vinyl"])
            };

            // 5. CafeDatabase
            var db = AssetDatabase.LoadAssetAtPath<CafeDatabase>(DatabasePath);
            if (db == null)
            {
                db = ScriptableObject.CreateInstance<CafeDatabase>();
                AssetDatabase.CreateAsset(db, DatabasePath);
            }

            db.ingredients = new List<IngredientData>(ingMap.Values);
            db.recipes = new List<RecipeData>(recipeMap.Values);
            db.customers = customers;
            db.decorations = decorations;
            EditorUtility.SetDirty(db);

            return db;
        }

        private static IngredientData CreateOrUpdateIngredient(string id, string displayName, IngredientCategory cat, Color color, Sprite icon, string desc)
        {
            string path = $"{SoFolder}/Ingredients/Ingredient_{id}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<IngredientData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<IngredientData>();
                AssetDatabase.CreateAsset(asset, path);
            }
            asset.id = id;
            asset.displayName = displayName;
            asset.category = cat;
            asset.liquidColor = color;
            asset.icon = icon;
            asset.description = desc;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static RecipeData CreateOrUpdateRecipe(string id, string displayName, string desc, string hint, IngredientData[] reqs, Color color, bool isIced, int price)
        {
            string path = $"{SoFolder}/Recipes/Recipe_{id}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<RecipeData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<RecipeData>();
                AssetDatabase.CreateAsset(asset, path);
            }
            asset.id = id;
            asset.displayName = displayName;
            asset.description = desc;
            asset.hintText = hint;
            asset.requiredIngredients = new List<IngredientData>(reqs);
            asset.drinkColor = color;
            asset.isIced = isIced;
            asset.basePrice = price;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static CustomerData CreateOrUpdateCustomer(string id, string name, string role, Color accent, Sprite portrait, List<CustomerData.CustomerVisitStory> visits)
        {
            string path = $"{SoFolder}/Customers/Customer_{id}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<CustomerData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<CustomerData>();
                AssetDatabase.CreateAsset(asset, path);
            }
            asset.id = id;
            asset.customerName = name;
            asset.roleTitle = role;
            asset.accentColor = accent;
            asset.portrait = portrait;
            asset.visits = visits;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static DecorationData CreateOrUpdateDecoration(string id, string name, string desc, int price, int bonus, string slotKey, Sprite sprite)
        {
            string path = $"{SoFolder}/Decorations/Decoration_{id}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<DecorationData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<DecorationData>();
                AssetDatabase.CreateAsset(asset, path);
            }
            asset.id = id;
            asset.displayName = name;
            asset.description = desc;
            asset.price = price;
            asset.tipBonusPerDrink = bonus;
            asset.slotKey = slotKey;
            asset.sprite = sprite;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static void BuildRainyCafeScene(CafeDatabase database, GeneratedSprites sprites, bool openSceneIfSafe)
        {
            Scene previousActive = SceneManager.GetActiveScene();
            bool canSwitchActive = openSceneIfSafe && (!previousActive.isDirty || string.IsNullOrEmpty(previousActive.path) || previousActive.path.EndsWith("SampleScene.unity") || previousActive.path == ScenePath);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 1. Main Camera
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.06f, 0.10f, 1f);
            camGo.transform.position = new Vector3(0f, 0f, -10f);

            var urpCamType = Type.GetType("UnityEngine.Rendering.Universal.UniversalAdditionalCameraData, Unity.RenderPipelines.Universal.Runtime");
            if (urpCamType != null)
            {
                camGo.AddComponent(urpCamType);
            }

            // 2. EventSystem (New Input System UI module)
            var eventGo = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            // 3. Managers
            var managersGo = new GameObject("Managers");
            var saveSys = managersGo.AddComponent<SaveSystem>();
            var audioMgr = managersGo.AddComponent<AudioManager>();
            var brewSys = managersGo.AddComponent<BrewingSystem>();
            var dlgSys = managersGo.AddComponent<DialogueSystem>();
            var custMgr = managersGo.AddComponent<CustomerManager>();
            var decoMgr = managersGo.AddComponent<DecorationManager>();
            var gameMgr = managersGo.AddComponent<GameManager>();

            // 4. Canvas chính (1920x1080 Responsive)
            var canvasGo = new GameObject("CafeCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(VietnameseFontApplier));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            // --- NỀN QUÁN (Bức tường gỗ ấm) ---
            var bgPanel = CreatePanel(canvasGo.transform, "CafeWallBackground", null, new Color(0.11f, 0.08f, 0.10f, 1f));
            StretchFull(bgPanel.rectTransform);

            // --- KHU VỰC SÂN KHẤU QUÁN (Nửa trên) ---
            var stageGo = new GameObject("CafeStage", typeof(RectTransform), typeof(CafeStageVisuals));
            stageGo.transform.SetParent(canvasGo.transform, false);
            var stageRt = stageGo.GetComponent<RectTransform>();
            stageRt.anchorMin = new Vector2(0f, 0.44f);
            stageRt.anchorMax = new Vector2(1f, 0.935f);
            stageRt.offsetMin = Vector2.zero;
            stageRt.offsetMax = Vector2.zero;
            var stageVisuals = stageGo.GetComponent<CafeStageVisuals>();

            // Cửa sổ đêm mưa bên trái
            var winFrame = CreatePanel(stageGo.transform, "RainyWindowFrame", sprites.RoundedPanel, new Color(0.24f, 0.17f, 0.14f, 1f));
            winFrame.rectTransform.anchorMin = new Vector2(0.04f, 0.24f);
            winFrame.rectTransform.anchorMax = new Vector2(0.42f, 0.92f);
            winFrame.rectTransform.offsetMin = Vector2.zero;
            winFrame.rectTransform.offsetMax = Vector2.zero;

            var winViewport = new GameObject("WindowViewport", typeof(RectTransform), typeof(Image), typeof(RectMask2D), typeof(RainWindowEffect));
            winViewport.transform.SetParent(winFrame.transform, false);
            var winVpRt = winViewport.GetComponent<RectTransform>();
            StretchFull(winVpRt, 16f);
            var winSkyImg = winViewport.GetComponent<Image>();
            winSkyImg.sprite = sprites.WindowSky;
            winSkyImg.preserveAspect = false;
            winSkyImg.raycastTarget = false;

            var rainEffect = winViewport.GetComponent<RainWindowEffect>();
            rainEffect.SetContainer(winVpRt);

            // Thanh gỗ chữ thập trên khung cửa sổ
            var barV = CreatePanel(winFrame.transform, "WindowBarV", null, new Color(0.24f, 0.17f, 0.14f, 0.95f));
            barV.rectTransform.anchorMin = new Vector2(0.5f, 0f);
            barV.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            barV.rectTransform.sizeDelta = new Vector2(12f, -24f);
            barV.raycastTarget = false;

            var barH = CreatePanel(winFrame.transform, "WindowBarH", null, new Color(0.24f, 0.17f, 0.14f, 0.95f));
            barH.rectTransform.anchorMin = new Vector2(0f, 0.52f);
            barH.rectTransform.anchorMax = new Vector2(1f, 0.52f);
            barH.rectTransform.sizeDelta = new Vector2(-24f, 12f);
            barH.raycastTarget = false;

            // Kệ gỗ trang trí bên phải sân khấu
            var shelf = CreatePanel(stageGo.transform, "RightWallShelf", sprites.RoundedPanel, new Color(0.29f, 0.20f, 0.16f, 1f));
            shelf.rectTransform.anchorMin = new Vector2(0.76f, 0.48f);
            shelf.rectTransform.anchorMax = new Vector2(0.95f, 0.53f);
            shelf.rectTransform.offsetMin = Vector2.zero;
            shelf.rectTransform.offsetMax = Vector2.zero;

            // Các vị trí đồ trang trí
            var decoSlots = new List<CafeStageVisuals.DecorationSlotView>();
            decoSlots.Add(CreateDecoSlot(stageGo.transform, "Deco_FairyLights", "fairy_lights", new Vector2(0.18f, 0.84f), new Vector2(0.82f, 1.00f)));
            decoSlots.Add(CreateDecoSlot(stageGo.transform, "Deco_Painting", "painting", new Vector2(0.45f, 0.54f), new Vector2(0.56f, 0.84f)));
            decoSlots.Add(CreateDecoSlot(stageGo.transform, "Deco_Lamp", "lamp", new Vector2(0.44f, 0.16f), new Vector2(0.54f, 0.45f)));
            decoSlots.Add(CreateDecoSlot(stageGo.transform, "Deco_Plant", "plant", new Vector2(0.03f, 0.04f), new Vector2(0.12f, 0.34f)));
            decoSlots.Add(CreateDecoSlot(stageGo.transform, "Deco_Vinyl", "vinyl", new Vector2(0.79f, 0.52f), new Vector2(0.92f, 0.80f)));
            decoSlots.Add(CreateDecoSlot(stageGo.transform, "Deco_Cat", "cat", new Vector2(0.84f, 0.02f), new Vector2(0.96f, 0.30f)));

            // Khu vực nhân vật khách hàng
            var custRootGo = new GameObject("CustomerRoot", typeof(RectTransform), typeof(CanvasGroup));
            custRootGo.transform.SetParent(stageGo.transform, false);
            var custRootRt = custRootGo.GetComponent<RectTransform>();
            custRootRt.anchorMin = new Vector2(0.54f, 0.02f);
            custRootRt.anchorMax = new Vector2(0.76f, 0.88f);
            custRootRt.offsetMin = Vector2.zero;
            custRootRt.offsetMax = Vector2.zero;
            var custCg = custRootGo.GetComponent<CanvasGroup>();

            var custGlowGo = new GameObject("MoodGlow", typeof(RectTransform), typeof(Image));
            custGlowGo.transform.SetParent(custRootGo.transform, false);
            var custGlowRt = custGlowGo.GetComponent<RectTransform>();
            StretchFull(custGlowRt, -20f);
            var custGlowImg = custGlowGo.GetComponent<Image>();
            custGlowImg.sprite = sprites.SoftCircle;
            custGlowImg.color = new Color(1f, 0.8f, 0.5f, 0.25f);
            custGlowImg.raycastTarget = false;

            var custImgGo = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
            custImgGo.transform.SetParent(custRootGo.transform, false);
            var custImgRt = custImgGo.GetComponent<RectTransform>();
            StretchFull(custImgRt);
            var custImg = custImgGo.GetComponent<Image>();
            custImg.preserveAspect = true;
            custImg.raycastTarget = false;

            stageVisuals.Configure(custRootRt, custCg, custImg, custGlowImg, decoSlots);

            // Thẻ nhắc đơn hàng (hiện góc trên phải sân khấu trong lúc pha chế)
            var orderCard = CreatePanel(stageGo.transform, "OrderReminderCard", sprites.RoundedPanel, new Color(0.18f, 0.14f, 0.13f, 0.94f));
            orderCard.rectTransform.anchorMin = new Vector2(0.45f, 0.72f);
            orderCard.rectTransform.anchorMax = new Vector2(0.76f, 0.95f);
            orderCard.rectTransform.offsetMin = Vector2.zero;
            orderCard.rectTransform.offsetMax = Vector2.zero;

            var orderTitle = CreateText(orderCard.transform, "OrderTitle", "Khách gọi: Trà Sữa Trân Châu", 21, FontStyle.Bold, new Color(0.98f, 0.84f, 0.52f, 1f), TextAnchor.MiddleLeft);
            orderTitle.rectTransform.anchorMin = new Vector2(0f, 0.50f);
            orderTitle.rectTransform.anchorMax = new Vector2(1f, 0.94f);
            orderTitle.rectTransform.offsetMin = new Vector2(18f, 0f);
            orderTitle.rectTransform.offsetMax = new Vector2(-18f, -4f);

            var orderHint = CreateText(orderCard.transform, "OrderHint", "Trà Đen + Sữa Tươi + Trân Châu", 17, FontStyle.Normal, new Color(0.86f, 0.92f, 0.86f, 1f), TextAnchor.MiddleLeft);
            orderHint.rectTransform.anchorMin = new Vector2(0f, 0.08f);
            orderHint.rectTransform.anchorMax = new Vector2(1f, 0.52f);
            orderHint.rectTransform.offsetMin = new Vector2(18f, 4f);
            orderHint.rectTransform.offsetMax = new Vector2(-18f, 0f);

            // Hộp hội thoại (nằm gọn phía dưới sân khấu)
            var dlgControllerGo = new GameObject("DialogueBoxController", typeof(RectTransform), typeof(DialogueBoxUI));
            dlgControllerGo.transform.SetParent(stageGo.transform, false);
            var dlgCtrlRt = dlgControllerGo.GetComponent<RectTransform>();
            dlgCtrlRt.anchorMin = new Vector2(0.05f, 0.03f);
            dlgCtrlRt.anchorMax = new Vector2(0.95f, 0.38f);
            dlgCtrlRt.offsetMin = Vector2.zero;
            dlgCtrlRt.offsetMax = Vector2.zero;
            var dialogueUI = dlgControllerGo.GetComponent<DialogueBoxUI>();

            var dlgPanel = CreatePanel(dlgControllerGo.transform, "DialoguePanel", sprites.RoundedPanel, new Color(0.11f, 0.09f, 0.11f, 0.95f));
            StretchFull(dlgPanel.rectTransform);

            var badgeImg = CreatePanel(dlgPanel.transform, "SpeakerBadge", sprites.RoundedPanel, new Color(0.90f, 0.68f, 0.42f, 1f));
            badgeImg.rectTransform.anchorMin = new Vector2(0f, 1f);
            badgeImg.rectTransform.anchorMax = new Vector2(0f, 1f);
            badgeImg.rectTransform.pivot = new Vector2(0f, 1f);
            badgeImg.rectTransform.anchoredPosition = new Vector2(24f, -14f);
            badgeImg.rectTransform.sizeDelta = new Vector2(160f, 40f);

            var speakerNameTxt = CreateText(badgeImg.transform, "SpeakerName", "Khách", 21, FontStyle.Bold, new Color(0.12f, 0.09f, 0.08f, 1f), TextAnchor.MiddleCenter);
            StretchFull(speakerNameTxt.rectTransform, 6f);

            var speakerRoleTxt = CreateText(dlgPanel.transform, "SpeakerRole", "Nghề nghiệp", 17, FontStyle.Italic, new Color(0.76f, 0.72f, 0.68f, 1f), TextAnchor.MiddleLeft);
            speakerRoleTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            speakerRoleTxt.rectTransform.anchorMax = new Vector2(0.7f, 1f);
            speakerRoleTxt.rectTransform.pivot = new Vector2(0f, 1f);
            speakerRoleTxt.rectTransform.anchoredPosition = new Vector2(198f, -14f);
            speakerRoleTxt.rectTransform.sizeDelta = new Vector2(400f, 40f);

            var dlgBodyTxt = CreateText(dlgPanel.transform, "BodyText", "...", 23, FontStyle.Normal, new Color(0.97f, 0.94f, 0.90f, 1f), TextAnchor.UpperLeft);
            dlgBodyTxt.rectTransform.anchorMin = new Vector2(0f, 0f);
            dlgBodyTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            dlgBodyTxt.rectTransform.offsetMin = new Vector2(28f, 18f);
            dlgBodyTxt.rectTransform.offsetMax = new Vector2(-210f, -62f);

            var nextBtn = CreateButton(dlgPanel.transform, "AdvanceButton", sprites.RoundedPanel, new Color(0.34f, 0.25f, 0.20f, 1f), "Tiếp tục ▶", 18, out Text nextLabel);
            var nextRt = nextBtn.GetComponent<RectTransform>();
            nextRt.anchorMin = new Vector2(1f, 0f);
            nextRt.anchorMax = new Vector2(1f, 0f);
            nextRt.pivot = new Vector2(1f, 0f);
            nextRt.anchoredPosition = new Vector2(-24f, 18f);
            nextRt.sizeDelta = new Vector2(168f, 48f);

            dialogueUI.Configure(dlgPanel.gameObject, badgeImg, speakerNameTxt, speakerRoleTxt, dlgBodyTxt, nextBtn, nextLabel, orderCard.gameObject, orderTitle, orderHint);

            // --- QUẦY PHA CHẾ GỖ (Nửa dưới) ---
            var counterBg = CreatePanel(canvasGo.transform, "WoodenCounter", null, new Color(0.20f, 0.14f, 0.11f, 1f));
            counterBg.rectTransform.anchorMin = new Vector2(0f, 0f);
            counterBg.rectTransform.anchorMax = new Vector2(1f, 0.44f);
            counterBg.rectTransform.offsetMin = Vector2.zero;
            counterBg.rectTransform.offsetMax = Vector2.zero;
            var counterCg = counterBg.gameObject.AddComponent<CanvasGroup>();
            var brewingUI = counterBg.gameObject.AddComponent<BrewingStationUI>();

            // Viền mặt bàn gỗ sáng nhẹ
            var counterTrim = CreatePanel(counterBg.transform, "CounterTopTrim", null, new Color(0.36f, 0.24f, 0.18f, 1f));
            counterTrim.rectTransform.anchorMin = new Vector2(0f, 1f);
            counterTrim.rectTransform.anchorMax = new Vector2(1f, 1f);
            counterTrim.rectTransform.pivot = new Vector2(0.5f, 1f);
            counterTrim.rectTransform.sizeDelta = new Vector2(0f, 10f);
            counterTrim.raycastTarget = false;

            // Nửa trái quầy: Lưới 8 nguyên liệu
            var ingSection = CreatePanel(counterBg.transform, "IngredientsSection", sprites.RoundedPanel, new Color(0.15f, 0.11f, 0.09f, 0.90f));
            ingSection.rectTransform.anchorMin = new Vector2(0.025f, 0.05f);
            ingSection.rectTransform.anchorMax = new Vector2(0.56f, 0.93f);
            ingSection.rectTransform.offsetMin = Vector2.zero;
            ingSection.rectTransform.offsetMax = Vector2.zero;

            var ingHeader = CreateText(ingSection.transform, "IngredientsHeader", "Nguyên liệu pha chế (Bấm hoặc kéo thả vào cốc)", 20, FontStyle.Bold, new Color(0.96f, 0.86f, 0.68f, 1f), TextAnchor.MiddleLeft);
            ingHeader.rectTransform.anchorMin = new Vector2(0f, 0.84f);
            ingHeader.rectTransform.anchorMax = new Vector2(1f, 0.98f);
            ingHeader.rectTransform.offsetMin = new Vector2(20f, 0f);
            ingHeader.rectTransform.offsetMax = new Vector2(-20f, 0f);

            var gridGo = new GameObject("IngredientsGrid", typeof(RectTransform), typeof(GridLayoutGroup));
            gridGo.transform.SetParent(ingSection.transform, false);
            var gridRt = gridGo.GetComponent<RectTransform>();
            gridRt.anchorMin = new Vector2(0f, 0.04f);
            gridRt.anchorMax = new Vector2(1f, 0.83f);
            gridRt.offsetMin = new Vector2(18f, 10f);
            gridRt.offsetMax = new Vector2(-18f, -4f);

            var gridLayout = gridGo.GetComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(226f, 136f);
            gridLayout.spacing = new Vector2(14f, 14f);
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 4;
            gridLayout.childAlignment = TextAnchor.MiddleCenter;

            var dragItems = new List<IngredientDragItem>();
            for (int i = 0; i < 8; i++)
            {
                dragItems.Add(CreateIngredientCard(gridGo.transform, i, sprites.RoundedPanel));
            }

            // Nửa phải quầy: Cốc pha chế + 3 ô nguyên liệu + Nút
            var cupSection = CreatePanel(counterBg.transform, "BrewingCupSection", sprites.RoundedPanel, new Color(0.15f, 0.11f, 0.09f, 0.90f));
            cupSection.rectTransform.anchorMin = new Vector2(0.575f, 0.05f);
            cupSection.rectTransform.anchorMax = new Vector2(0.975f, 0.93f);
            cupSection.rectTransform.offsetMin = Vector2.zero;
            cupSection.rectTransform.offsetMax = Vector2.zero;

            var brewStatusTxt = CreateText(cupSection.transform, "BrewStatusText", "Chọn hoặc kéo 3 nguyên liệu vào cốc (0/3)", 19, FontStyle.Bold, new Color(0.95f, 0.90f, 0.82f, 1f), TextAnchor.MiddleCenter);
            brewStatusTxt.rectTransform.anchorMin = new Vector2(0.03f, 0.84f);
            brewStatusTxt.rectTransform.anchorMax = new Vector2(0.97f, 0.97f);
            brewStatusTxt.rectTransform.offsetMin = Vector2.zero;
            brewStatusTxt.rectTransform.offsetMax = Vector2.zero;

            // Vùng cốc (DropZone)
            var cupZoneGo = new GameObject("CupDropZone", typeof(RectTransform), typeof(Image), typeof(CupDropZone));
            cupZoneGo.transform.SetParent(cupSection.transform, false);
            var cupZoneRt = cupZoneGo.GetComponent<RectTransform>();
            cupZoneRt.anchorMin = new Vector2(0.04f, 0.22f);
            cupZoneRt.anchorMax = new Vector2(0.42f, 0.82f);
            cupZoneRt.offsetMin = Vector2.zero;
            cupZoneRt.offsetMax = Vector2.zero;

            var highlightRingImg = cupZoneGo.GetComponent<Image>();
            highlightRingImg.sprite = sprites.SoftCircle;
            highlightRingImg.color = new Color(1f, 0.85f, 0.45f, 0f);

            var cupFillGo = new GameObject("CupLiquidFill", typeof(RectTransform), typeof(Image));
            cupFillGo.transform.SetParent(cupZoneGo.transform, false);
            var cupFillRt = cupFillGo.GetComponent<RectTransform>();
            cupFillRt.anchorMin = new Vector2(0.5f, 0.5f);
            cupFillRt.anchorMax = new Vector2(0.5f, 0.5f);
            cupFillRt.sizeDelta = new Vector2(210f, 210f);
            var cupFillImg = cupFillGo.GetComponent<Image>();
            cupFillImg.sprite = sprites.CupFill;
            cupFillImg.type = Image.Type.Filled;
            cupFillImg.fillMethod = Image.FillMethod.Vertical;
            cupFillImg.fillOrigin = (int)Image.OriginVertical.Bottom;
            cupFillImg.fillAmount = 0f;
            cupFillImg.raycastTarget = false;

            var cupBodyGo = new GameObject("CupBody", typeof(RectTransform), typeof(Image));
            cupBodyGo.transform.SetParent(cupZoneGo.transform, false);
            var cupBodyRt = cupBodyGo.GetComponent<RectTransform>();
            cupBodyRt.anchorMin = new Vector2(0.5f, 0.5f);
            cupBodyRt.anchorMax = new Vector2(0.5f, 0.5f);
            cupBodyRt.sizeDelta = new Vector2(210f, 210f);
            var cupBodyImg = cupBodyGo.GetComponent<Image>();
            cupBodyImg.sprite = sprites.CupBody;
            cupBodyImg.preserveAspect = true;
            cupBodyImg.raycastTarget = false;

            var iceBadgeGo = CreatePanel(cupZoneGo.transform, "IceBadge", sprites.RoundedPanel, new Color(0.45f, 0.76f, 0.94f, 0.92f));
            iceBadgeGo.rectTransform.anchorMin = new Vector2(0.5f, 0.82f);
            iceBadgeGo.rectTransform.anchorMax = new Vector2(0.5f, 0.82f);
            iceBadgeGo.rectTransform.sizeDelta = new Vector2(96f, 28f);
            var iceTxt = CreateText(iceBadgeGo.transform, "Txt", "❄ Có đá", 14, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            StretchFull(iceTxt.rectTransform);
            iceBadgeGo.gameObject.SetActive(false);

            var steamBadgeGo = CreatePanel(cupZoneGo.transform, "SteamBadge", sprites.RoundedPanel, new Color(0.95f, 0.72f, 0.42f, 0.92f));
            steamBadgeGo.rectTransform.anchorMin = new Vector2(0.5f, 0.86f);
            steamBadgeGo.rectTransform.anchorMax = new Vector2(0.5f, 0.86f);
            steamBadgeGo.rectTransform.sizeDelta = new Vector2(118f, 28f);
            var steamTxt = CreateText(steamBadgeGo.transform, "Txt", "♨ Nóng hổi", 14, FontStyle.Bold, new Color(0.16f, 0.10f, 0.08f, 1f), TextAnchor.MiddleCenter);
            StretchFull(steamTxt.rectTransform);
            steamBadgeGo.gameObject.SetActive(false);

            var cupDropZone = cupZoneGo.GetComponent<CupDropZone>();
            cupDropZone.Bind(brewingUI, highlightRingImg);

            // 3 Ô nguyên liệu bên phải cốc
            var slotIcons = new List<Image>();
            var slotLabels = new List<Text>();
            for (int s = 0; s < 3; s++)
            {
                float yMax = 0.80f - s * 0.19f;
                float yMin = yMax - 0.16f;
                var slotPanel = CreatePanel(cupSection.transform, $"Slot_{s + 1}", sprites.RoundedPanel, new Color(0.22f, 0.17f, 0.14f, 0.95f));
                slotPanel.rectTransform.anchorMin = new Vector2(0.45f, yMin);
                slotPanel.rectTransform.anchorMax = new Vector2(0.96f, yMax);
                slotPanel.rectTransform.offsetMin = Vector2.zero;
                slotPanel.rectTransform.offsetMax = Vector2.zero;

                var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                iconGo.transform.SetParent(slotPanel.transform, false);
                var iconRt = iconGo.GetComponent<RectTransform>();
                iconRt.anchorMin = new Vector2(0f, 0.5f);
                iconRt.anchorMax = new Vector2(0f, 0.5f);
                iconRt.pivot = new Vector2(0f, 0.5f);
                iconRt.anchoredPosition = new Vector2(10f, 0f);
                iconRt.sizeDelta = new Vector2(40f, 40f);
                var iconImg = iconGo.GetComponent<Image>();
                iconImg.enabled = false;

                var lbl = CreateText(slotPanel.transform, "Label", $"Ô {s + 1}", 17, FontStyle.Bold, new Color(0.66f, 0.60f, 0.54f, 1f), TextAnchor.MiddleLeft);
                lbl.rectTransform.anchorMin = new Vector2(0f, 0f);
                lbl.rectTransform.anchorMax = new Vector2(1f, 1f);
                lbl.rectTransform.offsetMin = new Vector2(60f, 2f);
                lbl.rectTransform.offsetMax = new Vector2(-10f, -2f);

                slotIcons.Add(iconImg);
                slotLabels.Add(lbl);
            }

            // 3 Nút hành động dưới cốc
            var clearBtn = CreateButton(cupSection.transform, "ClearCupButton", sprites.RoundedPanel, new Color(0.44f, 0.24f, 0.22f, 1f), "Đổ đi", 18, out _);
            PositionAnchored(clearBtn.GetComponent<RectTransform>(), new Vector2(0.04f, 0.05f), new Vector2(0.32f, 0.19f));

            var brewBtn = CreateButton(cupSection.transform, "BrewButton", sprites.RoundedPanel, new Color(0.72f, 0.50f, 0.24f, 1f), "Pha chế", 18, out _);
            PositionAnchored(brewBtn.GetComponent<RectTransform>(), new Vector2(0.35f, 0.05f), new Vector2(0.65f, 0.19f));

            var serveBtn = CreateButton(cupSection.transform, "ServeButton", sprites.RoundedPanel, new Color(0.28f, 0.56f, 0.36f, 1f), "Phục vụ", 18, out _);
            PositionAnchored(serveBtn.GetComponent<RectTransform>(), new Vector2(0.68f, 0.05f), new Vector2(0.96f, 0.19f));

            brewingUI.Configure(
                gridGo.transform,
                dragItems,
                cupDropZone,
                cupFillImg,
                iceBadgeGo.gameObject,
                steamBadgeGo.gameObject,
                slotIcons,
                slotLabels,
                brewStatusTxt,
                clearBtn,
                brewBtn,
                serveBtn,
                counterCg);

            // --- THANH HUD TRÊN CÙNG ---
            var topBar = CreatePanel(canvasGo.transform, "TopBar", null, new Color(0.08f, 0.06f, 0.08f, 0.92f));
            topBar.rectTransform.anchorMin = new Vector2(0f, 0.935f);
            topBar.rectTransform.anchorMax = new Vector2(1f, 1f);
            topBar.rectTransform.offsetMin = Vector2.zero;
            topBar.rectTransform.offsetMax = Vector2.zero;

            var nightTxt = CreateText(topBar.transform, "NightCounterText", "Đêm 1", 21, FontStyle.Bold, new Color(0.97f, 0.92f, 0.84f, 1f), TextAnchor.MiddleLeft);
            PositionAnchored(nightTxt.rectTransform, new Vector2(0.025f, 0.1f), new Vector2(0.28f, 0.9f));

            var coinsPill = CreatePanel(topBar.transform, "CoinsPill", sprites.RoundedPanel, new Color(0.24f, 0.18f, 0.12f, 1f));
            PositionAnchored(coinsPill.rectTransform, new Vector2(0.30f, 0.14f), new Vector2(0.43f, 0.86f));
            var coinsTxt = CreateText(coinsPill.transform, "CoinsText", "40 xu", 20, FontStyle.Bold, new Color(0.99f, 0.82f, 0.38f, 1f), TextAnchor.MiddleCenter);
            StretchFull(coinsTxt.rectTransform);

            var tipPill = CreatePanel(topBar.transform, "AmbiancePill", sprites.RoundedPanel, new Color(0.16f, 0.22f, 0.18f, 1f));
            PositionAnchored(tipPill.rectTransform, new Vector2(0.445f, 0.14f), new Vector2(0.595f, 0.86f));
            var ambianceTxt = CreateText(tipPill.transform, "AmbianceText", "Tip quán: +0 xu", 18, FontStyle.Bold, new Color(0.65f, 0.92f, 0.72f, 1f), TextAnchor.MiddleCenter);
            StretchFull(ambianceTxt.rectTransform);

            var recipeBtn = CreateButton(topBar.transform, "RecipeBookBtn", sprites.RoundedPanel, new Color(0.32f, 0.24f, 0.20f, 1f), "Sổ tay", 18, out _);
            PositionAnchored(recipeBtn.GetComponent<RectTransform>(), new Vector2(0.63f, 0.14f), new Vector2(0.735f, 0.86f));

            var shopBtn = CreateButton(topBar.transform, "ShopBtn", sprites.RoundedPanel, new Color(0.38f, 0.27f, 0.18f, 1f), "Trang trí", 18, out _);
            PositionAnchored(shopBtn.GetComponent<RectTransform>(), new Vector2(0.75f, 0.14f), new Vector2(0.865f, 0.86f));

            var settingsBtn = CreateButton(topBar.transform, "SettingsBtn", sprites.RoundedPanel, new Color(0.24f, 0.22f, 0.26f, 1f), "Cài đặt", 18, out _);
            PositionAnchored(settingsBtn.GetComponent<RectTransform>(), new Vector2(0.88f, 0.14f), new Vector2(0.975f, 0.86f));

            // --- TOAST BANNER ---
            var toastPanel = CreatePanel(canvasGo.transform, "ToastBanner", sprites.RoundedPanel, new Color(0.18f, 0.26f, 0.20f, 0.96f));
            toastPanel.rectTransform.anchorMin = new Vector2(0.32f, 0.865f);
            toastPanel.rectTransform.anchorMax = new Vector2(0.68f, 0.925f);
            toastPanel.rectTransform.offsetMin = Vector2.zero;
            toastPanel.rectTransform.offsetMax = Vector2.zero;
            var toastTxt = CreateText(toastPanel.transform, "ToastText", "+40 xu!", 20, FontStyle.Bold, new Color(0.95f, 0.98f, 0.90f, 1f), TextAnchor.MiddleCenter);
            StretchFull(toastTxt.rectTransform, 8f);
            toastPanel.gameObject.SetActive(false);

            // --- CÁC MODAL & OVERLAY ---
            var recipeBookUI = BuildRecipeBookModal(canvasGo.transform, sprites.RoundedPanel);
            var shopUI = BuildShopModal(canvasGo.transform, sprites.RoundedPanel);
            var settingsUI = BuildSettingsModal(canvasGo.transform, sprites.RoundedPanel);
            var nightSummaryUI = BuildNightSummaryModal(canvasGo.transform, sprites.RoundedPanel);
            var titleOverlayUI = BuildTitleOverlay(canvasGo.transform, sprites.RoundedPanel);

            // --- HUD CONTROLLER ---
            var hudCtrl = canvasGo.AddComponent<CafeHUDController>();
            hudCtrl.Configure(
                nightTxt,
                coinsTxt,
                ambianceTxt,
                recipeBtn,
                shopBtn,
                settingsBtn,
                toastPanel.gameObject,
                toastTxt,
                dialogueUI,
                brewingUI,
                recipeBookUI,
                shopUI,
                settingsUI,
                nightSummaryUI,
                titleOverlayUI);

            // --- NỐI THAM CHIẾU SERIALIZED CHO GAME MANAGER & DIALOGUE SYSTEM ---
            WireSerializedField(dlgSys, "audioManager", audioMgr);

            WireSerializedField(gameMgr, "database", database);
            WireSerializedField(gameMgr, "saveSystem", saveSys);
            WireSerializedField(gameMgr, "audioManager", audioMgr);
            WireSerializedField(gameMgr, "brewingSystem", brewSys);
            WireSerializedField(gameMgr, "dialogueSystem", dlgSys);
            WireSerializedField(gameMgr, "customerManager", custMgr);
            WireSerializedField(gameMgr, "decorationManager", decoMgr);
            WireSerializedField(gameMgr, "hudController", hudCtrl);
            WireSerializedField(gameMgr, "stageVisuals", stageVisuals);

            EditorSceneManager.SaveScene(scene, ScenePath);

            if (!canSwitchActive && !string.IsNullOrEmpty(previousActive.path) && File.Exists(previousActive.path))
            {
                EditorSceneManager.OpenScene(previousActive.path, OpenSceneMode.Single);
            }
        }

        private static CafeStageVisuals.DecorationSlotView CreateDecoSlot(Transform parent, string name, string slotKey, Vector2 minAnchor, Vector2 maxAnchor)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            PositionAnchored(rt, minAnchor, maxAnchor);
            var img = go.GetComponent<Image>();
            img.preserveAspect = true;
            img.raycastTarget = false;
            go.SetActive(false);

            return new CafeStageVisuals.DecorationSlotView
            {
                slotKey = slotKey,
                targetImage = img
            };
        }

        private static IngredientDragItem CreateIngredientCard(Transform parent, int index, Sprite panelSprite)
        {
            var card = CreatePanel(parent, $"IngredientCard_{index}", panelSprite, new Color(0.24f, 0.18f, 0.15f, 0.96f));
            var item = card.gameObject.AddComponent<IngredientDragItem>();

            var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            iconGo.transform.SetParent(card.transform, false);
            var iconRt = iconGo.GetComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0.5f, 0.44f);
            iconRt.anchorMax = new Vector2(0.5f, 0.94f);
            iconRt.sizeDelta = new Vector2(68f, 68f);
            iconRt.anchoredPosition = Vector2.zero;
            var iconImg = iconGo.GetComponent<Image>();
            iconImg.preserveAspect = true;
            iconImg.raycastTarget = false;

            var tagTxt = CreateText(card.transform, "Tag", "Cốt", 13, FontStyle.Bold, new Color(0.95f, 0.78f, 0.50f, 1f), TextAnchor.MiddleRight);
            tagTxt.rectTransform.anchorMin = new Vector2(0.5f, 0.74f);
            tagTxt.rectTransform.anchorMax = new Vector2(0.95f, 0.95f);
            tagTxt.rectTransform.offsetMin = Vector2.zero;
            tagTxt.rectTransform.offsetMax = Vector2.zero;
            tagTxt.raycastTarget = false;

            var nameTxt = CreateText(card.transform, "Name", "Nguyên liệu", 16, FontStyle.Bold, new Color(0.98f, 0.94f, 0.88f, 1f), TextAnchor.MiddleCenter);
            nameTxt.rectTransform.anchorMin = new Vector2(0.05f, 0.04f);
            nameTxt.rectTransform.anchorMax = new Vector2(0.95f, 0.36f);
            nameTxt.rectTransform.offsetMin = Vector2.zero;
            nameTxt.rectTransform.offsetMax = Vector2.zero;
            nameTxt.raycastTarget = false;

            WireSerializedField(item, "cardBackground", card);
            WireSerializedField(item, "iconImage", iconImg);
            WireSerializedField(item, "nameText", nameTxt);
            WireSerializedField(item, "tagText", tagTxt);

            return item;
        }

        private static RecipeBookUI BuildRecipeBookModal(Transform canvasRoot, Sprite panelSprite)
        {
            var dim = CreateModalDim(canvasRoot, "RecipeBookModal");
            var card = CreatePanel(dim.transform, "Window", panelSprite, new Color(0.14f, 0.11f, 0.10f, 0.98f));
            PositionAnchored(card.rectTransform, new Vector2(0.16f, 0.10f), new Vector2(0.84f, 0.90f));

            var title = CreateText(card.transform, "Title", "Sổ Tay Công Thức Quán Trà", 28, FontStyle.Bold, new Color(0.98f, 0.86f, 0.58f, 1f), TextAnchor.MiddleLeft);
            PositionAnchored(title.rectTransform, new Vector2(0.04f, 0.88f), new Vector2(0.75f, 0.97f));

            var closeBtn = CreateButton(card.transform, "CloseBtn", panelSprite, new Color(0.45f, 0.24f, 0.22f, 1f), "Đóng ✕", 18, out _);
            PositionAnchored(closeBtn.GetComponent<RectTransform>(), new Vector2(0.82f, 0.89f), new Vector2(0.96f, 0.96f));

            var listContent = CreateScrollList(card.transform, new Vector2(0.03f, 0.04f), new Vector2(0.97f, 0.86f));

            var ui = dim.gameObject.AddComponent<RecipeBookUI>();
            ui.Configure(closeBtn, listContent, panelSprite);
            dim.gameObject.SetActive(false);
            return ui;
        }

        private static ShopUI BuildShopModal(Transform canvasRoot, Sprite panelSprite)
        {
            var dim = CreateModalDim(canvasRoot, "ShopModal");
            var card = CreatePanel(dim.transform, "Window", panelSprite, new Color(0.14f, 0.11f, 0.10f, 0.98f));
            PositionAnchored(card.rectTransform, new Vector2(0.16f, 0.10f), new Vector2(0.84f, 0.90f));

            var title = CreateText(card.transform, "Title", "Cửa Hàng Trang Trí Quán", 28, FontStyle.Bold, new Color(0.98f, 0.86f, 0.58f, 1f), TextAnchor.MiddleLeft);
            PositionAnchored(title.rectTransform, new Vector2(0.04f, 0.88f), new Vector2(0.50f, 0.97f));

            var coinsTxt = CreateText(card.transform, "CoinsHeader", "Số xu hiện có: 40 xu", 20, FontStyle.Bold, new Color(0.99f, 0.82f, 0.38f, 1f), TextAnchor.MiddleRight);
            PositionAnchored(coinsTxt.rectTransform, new Vector2(0.50f, 0.88f), new Vector2(0.80f, 0.97f));

            var closeBtn = CreateButton(card.transform, "CloseBtn", panelSprite, new Color(0.45f, 0.24f, 0.22f, 1f), "Đóng ✕", 18, out _);
            PositionAnchored(closeBtn.GetComponent<RectTransform>(), new Vector2(0.82f, 0.89f), new Vector2(0.96f, 0.96f));

            var listContent = CreateScrollList(card.transform, new Vector2(0.03f, 0.04f), new Vector2(0.97f, 0.86f));

            var ui = dim.gameObject.AddComponent<ShopUI>();
            ui.Configure(closeBtn, coinsTxt, listContent, panelSprite);
            dim.gameObject.SetActive(false);
            return ui;
        }

        private static SettingsUI BuildSettingsModal(Transform canvasRoot, Sprite panelSprite)
        {
            var dim = CreateModalDim(canvasRoot, "SettingsModal");
            var card = CreatePanel(dim.transform, "Window", panelSprite, new Color(0.14f, 0.11f, 0.11f, 0.98f));
            PositionAnchored(card.rectTransform, new Vector2(0.28f, 0.18f), new Vector2(0.72f, 0.82f));

            var title = CreateText(card.transform, "Title", "Cài Đặt & Lưu Tiến Độ", 26, FontStyle.Bold, new Color(0.98f, 0.86f, 0.58f, 1f), TextAnchor.MiddleLeft);
            PositionAnchored(title.rectTransform, new Vector2(0.06f, 0.85f), new Vector2(0.74f, 0.95f));

            var closeBtn = CreateButton(card.transform, "CloseBtn", panelSprite, new Color(0.45f, 0.24f, 0.22f, 1f), "Đóng ✕", 17, out _);
            PositionAnchored(closeBtn.GetComponent<RectTransform>(), new Vector2(0.77f, 0.86f), new Vector2(0.94f, 0.94f));

            var musicSlider = CreateLabeledSlider(card.transform, "Nhạc nền Lo-fi", 0.70f, panelSprite);
            var rainSlider = CreateLabeledSlider(card.transform, "Tiếng mưa rơi", 0.55f, panelSprite);
            var sfxSlider = CreateLabeledSlider(card.transform, "Hiệu ứng âm thanh", 0.40f, panelSprite);

            var saveBtn = CreateButton(card.transform, "SaveNowBtn", panelSprite, new Color(0.28f, 0.52f, 0.36f, 1f), "Lưu tiến độ ngay", 18, out _);
            PositionAnchored(saveBtn.GetComponent<RectTransform>(), new Vector2(0.06f, 0.20f), new Vector2(0.48f, 0.30f));

            var resetBtn = CreateButton(card.transform, "ResetBtn", panelSprite, new Color(0.55f, 0.24f, 0.24f, 1f), "Xóa dữ liệu & Chơi lại", 17, out Text resetLabel);
            PositionAnchored(resetBtn.GetComponent<RectTransform>(), new Vector2(0.52f, 0.20f), new Vector2(0.94f, 0.30f));

            var noteTxt = CreateText(card.transform, "NoteText", "File lưu JSON...", 14, FontStyle.Normal, new Color(0.76f, 0.72f, 0.68f, 0.95f), TextAnchor.UpperLeft);
            PositionAnchored(noteTxt.rectTransform, new Vector2(0.06f, 0.04f), new Vector2(0.94f, 0.17f));

            var ui = dim.gameObject.AddComponent<SettingsUI>();
            ui.Configure(closeBtn, musicSlider, rainSlider, sfxSlider, saveBtn, resetBtn, resetLabel, noteTxt);
            dim.gameObject.SetActive(false);
            return ui;
        }

        private static NightSummaryUI BuildNightSummaryModal(Transform canvasRoot, Sprite panelSprite)
        {
            var dim = CreateModalDim(canvasRoot, "NightSummaryModal");
            var card = CreatePanel(dim.transform, "Window", panelSprite, new Color(0.14f, 0.11f, 0.10f, 0.98f));
            PositionAnchored(card.rectTransform, new Vector2(0.26f, 0.20f), new Vector2(0.74f, 0.80f));

            var title = CreateText(card.transform, "Title", "Kết thúc Đêm 1", 30, FontStyle.Bold, new Color(0.98f, 0.84f, 0.50f, 1f), TextAnchor.MiddleCenter);
            PositionAnchored(title.rectTransform, new Vector2(0.06f, 0.82f), new Vector2(0.94f, 0.94f));

            var body = CreateText(card.transform, "Body", "...", 21, FontStyle.Normal, new Color(0.94f, 0.90f, 0.85f, 1f), TextAnchor.UpperLeft);
            PositionAnchored(body.rectTransform, new Vector2(0.08f, 0.24f), new Vector2(0.92f, 0.78f));

            var shopBtn = CreateButton(card.transform, "ShopBtn", panelSprite, new Color(0.52f, 0.36f, 0.20f, 1f), "Mở Cửa Hàng Trang Trí", 19, out _);
            PositionAnchored(shopBtn.GetComponent<RectTransform>(), new Vector2(0.08f, 0.07f), new Vector2(0.48f, 0.19f));

            var nextBtn = CreateButton(card.transform, "NextNightBtn", panelSprite, new Color(0.28f, 0.56f, 0.36f, 1f), "Sang Đêm Tiếp Theo ▶", 19, out _);
            PositionAnchored(nextBtn.GetComponent<RectTransform>(), new Vector2(0.52f, 0.07f), new Vector2(0.92f, 0.19f));

            var ui = dim.gameObject.AddComponent<NightSummaryUI>();
            ui.Configure(title, body, shopBtn, nextBtn);
            dim.gameObject.SetActive(false);
            return ui;
        }

        private static TitleOverlayUI BuildTitleOverlay(Transform canvasRoot, Sprite panelSprite)
        {
            var dim = CreatePanel(canvasRoot, "TitleOverlay", null, new Color(0.05f, 0.04f, 0.07f, 0.76f));
            StretchFull(dim.rectTransform);

            var card = CreatePanel(dim.transform, "TitleCard", panelSprite, new Color(0.14f, 0.10f, 0.10f, 0.96f));
            PositionAnchored(card.rectTransform, new Vector2(0.26f, 0.18f), new Vector2(0.74f, 0.84f));

            var title = CreateText(card.transform, "GameTitle", "Quán Trà Đêm Mưa", 44, FontStyle.Bold, new Color(0.99f, 0.84f, 0.52f, 1f), TextAnchor.MiddleCenter);
            PositionAnchored(title.rectTransform, new Vector2(0.06f, 0.74f), new Vector2(0.94f, 0.92f));

            var subtitle = CreateText(card.transform, "Subtitle", "Pha một ly ấm, lắng nghe chuyện đời giữa tiếng mưa rơi", 21, FontStyle.Italic, new Color(0.84f, 0.88f, 0.92f, 1f), TextAnchor.MiddleCenter);
            PositionAnchored(subtitle.rectTransform, new Vector2(0.06f, 0.63f), new Vector2(0.94f, 0.74f));

            var guide = CreateText(card.transform, "GuideBox",
                "Cách chơi:\n" +
                "1. Đọc lời nhắn và yêu cầu của từng vị khách.\n" +
                "2. Bấm hoặc kéo-thả 3 nguyên liệu vào cốc rồi nhấn 'Pha chế' -> 'Phục vụ'.\n" +
                "3. Nhận xu mua đồ trang trí quán và mở khóa toàn bộ công thức!",
                18, FontStyle.Normal, new Color(0.90f, 0.86f, 0.80f, 1f), TextAnchor.MiddleLeft);
            PositionAnchored(guide.rectTransform, new Vector2(0.10f, 0.34f), new Vector2(0.90f, 0.60f));

            var contBtn = CreateButton(card.transform, "ContinueButton", panelSprite, new Color(0.28f, 0.56f, 0.36f, 1f), "Tiếp tục (Đêm 1)", 21, out Text contLabel);
            PositionAnchored(contBtn.GetComponent<RectTransform>(), new Vector2(0.22f, 0.18f), new Vector2(0.78f, 0.30f));

            var newBtn = CreateButton(card.transform, "NewGameButton", panelSprite, new Color(0.68f, 0.45f, 0.22f, 1f), "Bắt đầu mở quán", 21, out _);
            PositionAnchored(newBtn.GetComponent<RectTransform>(), new Vector2(0.22f, 0.05f), new Vector2(0.78f, 0.16f));

            var ui = dim.gameObject.AddComponent<TitleOverlayUI>();
            ui.Configure(contBtn, contLabel, newBtn);
            return ui;
        }

        private static Transform CreateScrollList(Transform parent, Vector2 minAnchor, Vector2 maxAnchor)
        {
            var scrollGo = new GameObject("ScrollView", typeof(RectTransform), typeof(Image), typeof(ScrollRect), typeof(Mask));
            scrollGo.transform.SetParent(parent, false);
            var scrollRt = scrollGo.GetComponent<RectTransform>();
            PositionAnchored(scrollRt, minAnchor, maxAnchor);

            var maskImg = scrollGo.GetComponent<Image>();
            maskImg.color = new Color(0f, 0f, 0f, 0.02f);
            scrollGo.GetComponent<Mask>().showMaskGraphic = false;

            var contentGo = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentGo.transform.SetParent(scrollGo.transform, false);
            var contentRt = contentGo.GetComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0f, 1f);
            contentRt.anchorMax = new Vector2(1f, 1f);
            contentRt.pivot = new Vector2(0.5f, 1f);
            contentRt.anchoredPosition = Vector2.zero;
            contentRt.sizeDelta = new Vector2(0f, 0f);

            var vlg = contentGo.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.padding = new RectOffset(6, 6, 6, 6);
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = contentGo.GetComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var sr = scrollGo.GetComponent<ScrollRect>();
            sr.content = contentRt;
            sr.horizontal = false;
            sr.vertical = true;
            sr.scrollSensitivity = 28f;

            return contentGo.transform;
        }

        private static Slider CreateLabeledSlider(Transform parent, string labelText, float yAnchor, Sprite panelSprite)
        {
            var lbl = CreateText(parent, $"Label_{labelText}", labelText, 19, FontStyle.Bold, new Color(0.95f, 0.90f, 0.84f, 1f), TextAnchor.MiddleLeft);
            PositionAnchored(lbl.rectTransform, new Vector2(0.06f, yAnchor - 0.05f), new Vector2(0.44f, yAnchor + 0.05f));

            var sliderGo = new GameObject($"Slider_{labelText}", typeof(RectTransform), typeof(Slider));
            sliderGo.transform.SetParent(parent, false);
            var sliderRt = sliderGo.GetComponent<RectTransform>();
            PositionAnchored(sliderRt, new Vector2(0.46f, yAnchor - 0.03f), new Vector2(0.94f, yAnchor + 0.03f));

            var bg = CreatePanel(sliderGo.transform, "Background", panelSprite, new Color(0.26f, 0.22f, 0.20f, 1f));
            StretchFull(bg.rectTransform, 6f);

            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(sliderGo.transform, false);
            StretchFull(fillArea.GetComponent<RectTransform>(), 6f);

            var fill = CreatePanel(fillArea.transform, "Fill", panelSprite, new Color(0.88f, 0.62f, 0.30f, 1f));
            StretchFull(fill.rectTransform);

            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(sliderGo.transform, false);
            StretchFull(handleArea.GetComponent<RectTransform>(), 6f);

            var handle = CreatePanel(handleArea.transform, "Handle", panelSprite, new Color(0.98f, 0.92f, 0.82f, 1f));
            handle.rectTransform.sizeDelta = new Vector2(22f, 28f);

            var slider = sliderGo.GetComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            return slider;
        }

        private static Image CreateModalDim(Transform parent, string name)
        {
            var dim = CreatePanel(parent, name, null, new Color(0.02f, 0.02f, 0.04f, 0.72f));
            StretchFull(dim.rectTransform);
            return dim;
        }

        private static Image CreatePanel(Transform parent, string name, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.type = (sprite != null && sprite.border != Vector4.zero) ? Image.Type.Sliced : Image.Type.Simple;
            img.color = color;
            return img;
        }

        private static Text CreateText(Transform parent, string name, string content, int fontSize, FontStyle style, Color color, TextAnchor align)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.text = content;
            t.fontSize = fontSize;
            t.fontStyle = style;
            t.color = color;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            VietnameseFontProvider.ApplyToText(t);
            return t;
        }

        private static Button CreateButton(Transform parent, string name, Sprite sprite, Color bgColor, string label, int fontSize, out Text labelText)
        {
            var img = CreatePanel(parent, name, sprite, bgColor);
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;

            var colors = btn.colors;
            colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            colors.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            colors.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.6f);
            btn.colors = colors;

            labelText = CreateText(img.transform, "Label", label, fontSize, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            StretchFull(labelText.rectTransform, 4f);
            labelText.raycastTarget = false;
            return btn;
        }

        private static void StretchFull(RectTransform rt, float padding = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(padding, padding);
            rt.offsetMax = new Vector2(-padding, -padding);
        }

        private static void PositionAnchored(RectTransform rt, Vector2 minAnchor, Vector2 maxAnchor)
        {
            rt.anchorMin = minAnchor;
            rt.anchorMax = maxAnchor;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void WireSerializedField(UnityEngine.Object target, string fieldName, UnityEngine.Object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(fieldName);
            if (prop != null)
            {
                prop.objectReferenceValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            else
            {
                Debug.LogWarning($"[RainyCafeProjectBuilder] Không tìm thấy field '{fieldName}' trên {target.GetType().Name}");
            }
        }

        private static void EnsureSceneInBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(s => s == null || s.path == ScenePath);
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
