using System;
using RainyCafe.Core;
using RainyCafe.Data;
using UnityEngine;

namespace RainyCafe.Gameplay
{
    /// <summary>
    /// Quản lý mua, sở hữu và bật/tắt trưng bày các món đồ trang trí quán.
    /// </summary>
    public class DecorationManager : MonoBehaviour
    {
        private CafeDatabase _database;
        private SaveData _save;

        public event Action OnDecorationsChanged;

        public void Initialize(CafeDatabase database, SaveData saveData)
        {
            _database = database;
            _save = saveData;
            OnDecorationsChanged?.Invoke();
        }

        public bool IsOwned(string decorationId)
        {
            return _save != null && _save.ownedDecorationIds != null && _save.ownedDecorationIds.Contains(decorationId);
        }

        public bool IsActive(string decorationId)
        {
            return _save != null && _save.activeDecorationIds != null && _save.activeDecorationIds.Contains(decorationId);
        }

        public int GetTotalTipBonus()
        {
            if (_database == null || _save == null || _save.activeDecorationIds == null)
                return 0;

            int total = 0;
            for (int i = 0; i < _save.activeDecorationIds.Count; i++)
            {
                var deco = _database.GetDecorationById(_save.activeDecorationIds[i]);
                if (deco != null)
                {
                    total += deco.tipBonusPerDrink;
                }
            }
            return total;
        }

        public bool TryBuyDecoration(DecorationData deco, GameManager gameManager)
        {
            if (deco == null || _save == null || gameManager == null)
                return false;

            if (IsOwned(deco.id))
                return false;

            if (!gameManager.TrySpendCoins(deco.price))
                return false;

            _save.ownedDecorationIds.Add(deco.id);
            if (!_save.activeDecorationIds.Contains(deco.id))
            {
                _save.activeDecorationIds.Add(deco.id);
            }

            gameManager.SaveProgress();
            OnDecorationsChanged?.Invoke();
            return true;
        }

        public void ToggleDecoration(DecorationData deco, GameManager gameManager)
        {
            if (deco == null || _save == null || !IsOwned(deco.id))
                return;

            if (_save.activeDecorationIds.Contains(deco.id))
            {
                _save.activeDecorationIds.Remove(deco.id);
            }
            else
            {
                _save.activeDecorationIds.Add(deco.id);
            }

            gameManager?.SaveProgress();
            OnDecorationsChanged?.Invoke();
        }
    }
}
