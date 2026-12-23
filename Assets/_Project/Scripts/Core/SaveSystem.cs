using System;
using System.IO;
using RainyCafe.Data;
using UnityEngine;

namespace RainyCafe.Core
{
    /// <summary>
    /// Quản lý lưu và tải tiến độ game dưới dạng JSON tại Application.persistentDataPath.
    /// </summary>
    public class SaveSystem : MonoBehaviour
    {
        private const string FileName = "rainy_cafe_save.json";

        public string SaveFilePath => Path.Combine(Application.persistentDataPath, FileName);

        public bool HasExistingSave()
        {
            return File.Exists(SaveFilePath);
        }

        public SaveData LoadOrCreate()
        {
            if (File.Exists(SaveFilePath))
            {
                try
                {
                    string json = File.ReadAllText(SaveFilePath);
                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        var loaded = JsonUtility.FromJson<SaveData>(json);
                        if (loaded != null)
                        {
                            loaded.EnsureDefaults();
                            return loaded;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[SaveSystem] Không thể đọc file lưu, tạo mới. Chi tiết: {ex.Message}");
                }
            }

            var fresh = new SaveData();
            fresh.EnsureDefaults();
            return fresh;
        }

        public void Save(SaveData data)
        {
            if (data == null) return;

            try
            {
                data.EnsureDefaults();
                string json = JsonUtility.ToJson(data, true);
                string dir = Path.GetDirectoryName(SaveFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                File.WriteAllText(SaveFilePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveSystem] Lỗi khi lưu JSON: {ex.Message}");
            }
        }

        public SaveData ResetSave()
        {
            try
            {
                if (File.Exists(SaveFilePath))
                {
                    File.Delete(SaveFilePath);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Không thể xóa file lưu: {ex.Message}");
            }

            var fresh = new SaveData();
            fresh.EnsureDefaults();
            Save(fresh);
            return fresh;
        }
    }
}
