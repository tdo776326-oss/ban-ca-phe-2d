using System.Collections.Generic;
using RainyCafe.Data;
using UnityEngine;

namespace RainyCafe.Gameplay
{
    public struct ServeResult
    {
        public bool IsPerfect;
        public int BaseCoins;
        public int TipCoins;
        public int DecoBonusCoins;
        public int TotalCoinsEarned;
        public string[] ReactionLines;
    }

    /// <summary>
    /// Quản lý danh sách khách ghé quán mỗi đêm và đánh giá đồ uống được phục vụ.
    /// </summary>
    public class CustomerManager : MonoBehaviour
    {
        public const int CustomersPerNight = 3;

        private struct ScheduledVisit
        {
            public CustomerData Customer;
            public CustomerData.CustomerVisitStory Visit;
        }

        private readonly List<ScheduledVisit> _tonightQueue = new List<ScheduledVisit>();
        private int _currentIndex = -1;

        public int DrinksServedTonight { get; private set; }
        public int PerfectOrdersTonight { get; private set; }
        public int CoinsEarnedTonight { get; private set; }
        public int DecoBonusEarnedTonight { get; private set; }

        public int CustomersInNightCount => _tonightQueue.Count;
        public int CurrentCustomerNumber => (_currentIndex >= 0 && _currentIndex < _tonightQueue.Count) ? (_currentIndex + 1) : 0;

        public CustomerData CurrentCustomer =>
            (_currentIndex >= 0 && _currentIndex < _tonightQueue.Count) ? _tonightQueue[_currentIndex].Customer : null;

        public CustomerData.CustomerVisitStory CurrentVisit =>
            (_currentIndex >= 0 && _currentIndex < _tonightQueue.Count) ? _tonightQueue[_currentIndex].Visit : null;

        public void PrepareNight(CafeDatabase database, int nightNumber)
        {
            _tonightQueue.Clear();
            _currentIndex = -1;
            DrinksServedTonight = 0;
            PerfectOrdersTonight = 0;
            CoinsEarnedTonight = 0;
            DecoBonusEarnedTonight = 0;

            if (database == null || database.customers == null || database.customers.Count == 0)
                return;

            // Đêm 1 & 2 được sắp lịch cố định để người chơi gặp đủ cả 5 nhân vật và trải nghiệm đa dạng công thức.
            if (nightNumber == 1)
            {
                TryAddVisit(database, "minh", 0);
                TryAddVisit(database, "linh", 0);
                TryAddVisit(database, "hung", 0);
            }
            else if (nightNumber == 2)
            {
                TryAddVisit(database, "vy", 0);
                TryAddVisit(database, "lan", 0);
                TryAddVisit(database, "minh", 1);
            }
            else
            {
                // Từ đêm 3 trở đi: chọn 3 khách khác nhau theo seed của số đêm để luôn mới mẻ nhưng ổn định.
                var pool = new List<CustomerData>();
                for (int i = 0; i < database.customers.Count; i++)
                {
                    if (database.customers[i] != null && database.customers[i].visits.Count > 0)
                        pool.Add(database.customers[i]);
                }

                var rng = new System.Random(nightNumber * 7919);
                for (int i = pool.Count - 1; i > 0; i--)
                {
                    int swapIdx = rng.Next(0, i + 1);
                    (pool[i], pool[swapIdx]) = (pool[swapIdx], pool[i]);
                }

                int count = Mathf.Min(CustomersPerNight, pool.Count);
                for (int i = 0; i < count; i++)
                {
                    var cust = pool[i];
                    int visitIdx = (nightNumber + i) % cust.visits.Count;
                    _tonightQueue.Add(new ScheduledVisit
                    {
                        Customer = cust,
                        Visit = cust.visits[visitIdx]
                    });
                }
            }

            // Phòng trường hợp thiếu dữ liệu khách hàng
            while (_tonightQueue.Count < CustomersPerNight && database.customers.Count > 0)
            {
                var fallback = database.customers[_tonightQueue.Count % database.customers.Count];
                if (fallback != null && fallback.visits.Count > 0)
                {
                    _tonightQueue.Add(new ScheduledVisit
                    {
                        Customer = fallback,
                        Visit = fallback.visits[0]
                    });
                }
                else
                {
                    break;
                }
            }
        }

        public bool MoveToNextCustomer()
        {
            _currentIndex++;
            return _currentIndex < _tonightQueue.Count;
        }

        public ServeResult EvaluateServe(RecipeData brewedRecipe, int decorationTipBonus)
        {
            var visit = CurrentVisit;
            bool isPerfect = visit != null
                && visit.orderedRecipe != null
                && brewedRecipe != null
                && brewedRecipe.id == visit.orderedRecipe.id;

            int baseCoins;
            int tipCoins;
            int decoCoins;
            string[] lines;

            if (isPerfect)
            {
                baseCoins = visit.orderedRecipe.basePrice;
                tipCoins = Mathf.Max(0, visit.baseTip);
                decoCoins = Mathf.Max(0, decorationTipBonus);
                lines = (visit.perfectReactionLines != null && visit.perfectReactionLines.Length > 0)
                    ? visit.perfectReactionLines
                    : new[] { "Tuyệt vời quá, đúng hương vị mình đang thèm luôn!" };
                PerfectOrdersTonight++;
            }
            else
            {
                baseCoins = 12;
                tipCoins = 0;
                decoCoins = Mathf.Max(0, decorationTipBonus / 2);
                lines = (visit != null && visit.gentleMissLines != null && visit.gentleMissLines.Length > 0)
                    ? visit.gentleMissLines
                    : new[] { "Hương vị hơi khác món mình gọi một chút, nhưng vẫn ấm áp lắm. Cảm ơn bạn nhé!" };
            }

            int total = baseCoins + tipCoins + decoCoins;
            DrinksServedTonight++;
            CoinsEarnedTonight += total;
            DecoBonusEarnedTonight += decoCoins;

            return new ServeResult
            {
                IsPerfect = isPerfect,
                BaseCoins = baseCoins,
                TipCoins = tipCoins,
                DecoBonusCoins = decoCoins,
                TotalCoinsEarned = total,
                ReactionLines = lines
            };
        }

        private void TryAddVisit(CafeDatabase db, string customerId, int visitIndex)
        {
            var cust = db.GetCustomerById(customerId);
            if (cust == null || cust.visits == null || cust.visits.Count == 0)
                return;

            int safeIdx = Mathf.Clamp(visitIndex, 0, cust.visits.Count - 1);
            _tonightQueue.Add(new ScheduledVisit
            {
                Customer = cust,
                Visit = cust.visits[safeIdx]
            });
        }
    }
}
