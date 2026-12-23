using System;
using System.Collections;
using System.Collections.Generic;
using RainyCafe.Core;
using RainyCafe.Data;
using UnityEngine;

namespace RainyCafe.Gameplay
{
    /// <summary>
    /// Quản lý cốc pha chế: thêm tối đa 3 nguyên liệu, pha chế đối chiếu công thức và làm sạch cốc.
    /// </summary>
    public class BrewingSystem : MonoBehaviour
    {
        public const int MaxIngredients = 3;

        private readonly List<IngredientData> _selectedIngredients = new List<IngredientData>(MaxIngredients);
        private Coroutine _brewCoroutine;

        public IReadOnlyList<IngredientData> SelectedIngredients => _selectedIngredients;
        public bool IsBrewing { get; private set; }
        public bool IsBrewed { get; private set; }
        public RecipeData BrewedRecipe { get; private set; }
        public Color CurrentLiquidColor { get; private set; } = new Color(0.55f, 0.42f, 0.32f, 1f);
        public bool HasIce { get; private set; }

        public event Action OnCupChanged;
        public event Action OnBrewStarted;
        public event Action<RecipeData> OnBrewCompleted;

        public bool TryAddIngredient(IngredientData ingredient, AudioManager audioManager = null)
        {
            if (ingredient == null || IsBrewing || IsBrewed)
                return false;

            if (_selectedIngredients.Count >= MaxIngredients)
                return false;

            _selectedIngredients.Add(ingredient);
            if (ingredient.id == "ice")
            {
                HasIce = true;
            }

            RecalculateLiquidColor();
            audioManager?.PlayPour();
            OnCupChanged?.Invoke();
            return true;
        }

        public bool CanBrew()
        {
            return !IsBrewing && !IsBrewed && _selectedIngredients.Count == MaxIngredients;
        }

        public void ClearCup(AudioManager audioManager = null)
        {
            if (_brewCoroutine != null)
            {
                StopCoroutine(_brewCoroutine);
                _brewCoroutine = null;
            }

            bool hadContent = _selectedIngredients.Count > 0 || IsBrewed;
            _selectedIngredients.Clear();
            IsBrewing = false;
            IsBrewed = false;
            BrewedRecipe = null;
            HasIce = false;
            CurrentLiquidColor = new Color(0.55f, 0.42f, 0.32f, 1f);

            if (hadContent)
            {
                audioManager?.PlayClick();
            }

            OnCupChanged?.Invoke();
        }

        public void Brew(CafeDatabase database, AudioManager audioManager = null)
        {
            if (!CanBrew() || database == null)
                return;

            if (_brewCoroutine != null)
            {
                StopCoroutine(_brewCoroutine);
            }

            _brewCoroutine = StartCoroutine(BrewRoutine(database, audioManager));
        }

        public void ConsumeDrink()
        {
            ClearCup(null);
        }

        private IEnumerator BrewRoutine(CafeDatabase database, AudioManager audioManager)
        {
            IsBrewing = true;
            audioManager?.PlayBrew();
            OnBrewStarted?.Invoke();
            OnCupChanged?.Invoke();

            yield return new WaitForSeconds(0.48f);

            BrewedRecipe = database.FindRecipe(_selectedIngredients);
            if (BrewedRecipe != null)
            {
                CurrentLiquidColor = BrewedRecipe.drinkColor;
                HasIce = BrewedRecipe.isIced || HasIce;
            }
            else
            {
                RecalculateLiquidColor();
            }

            IsBrewing = false;
            IsBrewed = true;
            _brewCoroutine = null;

            OnCupChanged?.Invoke();
            OnBrewCompleted?.Invoke(BrewedRecipe);
        }

        private void RecalculateLiquidColor()
        {
            if (_selectedIngredients.Count == 0)
            {
                CurrentLiquidColor = new Color(0.55f, 0.42f, 0.32f, 1f);
                return;
            }

            Color sum = Color.black;
            int weightSum = 0;
            for (int i = 0; i < _selectedIngredients.Count; i++)
            {
                var ing = _selectedIngredients[i];
                if (ing == null) continue;
                int weight = ing.category == IngredientCategory.Base ? 2 : 1;
                sum += ing.liquidColor * weight;
                weightSum += weight;
            }

            if (weightSum > 0)
            {
                Color blended = sum / weightSum;
                blended.a = 1f;
                CurrentLiquidColor = blended;
            }
        }
    }
}
