using System;
using System.Collections;
using RainyCafe.Data;
using RainyCafe.Gameplay;
using RainyCafe.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RainyCafe.Core
{
    public enum GameState
    {
        Title,
        CustomerArriving,
        DialogueIntro,
        Brewing,
        DialogueReaction,
        NightSummary
    }

    /// <summary>
    /// Bộ điều phối trung tâm của game Quán Trà Đêm Mưa.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private CafeDatabase database;

        [Header("Systems")]
        [SerializeField] private SaveSystem saveSystem;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private BrewingSystem brewingSystem;
        [SerializeField] private DialogueSystem dialogueSystem;
        [SerializeField] private CustomerManager customerManager;
        [SerializeField] private DecorationManager decorationManager;

        [Header("UI")]
        [SerializeField] private CafeHUDController hudController;
        [SerializeField] private CafeStageVisuals stageVisuals;

        public CafeDatabase Database => database;
        public SaveSystem SaveSystem => saveSystem;
        public AudioManager AudioManager => audioManager;
        public BrewingSystem BrewingSystem => brewingSystem;
        public DialogueSystem DialogueSystem => dialogueSystem;
        public CustomerManager CustomerManager => customerManager;
        public DecorationManager DecorationManager => decorationManager;
        public SaveData CurrentSave { get; private set; }
        public GameState CurrentState { get; private set; } = GameState.Title;

        public event Action<int> OnCoinsChanged;
        public event Action<GameState> OnStateChanged;
        public event Action<int, int, int> OnNightProgressChanged; // night, customerIndex1Based, totalCustomers

        private Coroutine _transitionRoutine;

        private void Awake()
        {
            ResolveMissingReferences();
            CurrentSave = saveSystem != null ? saveSystem.LoadOrCreate() : new SaveData();
            CurrentSave.EnsureDefaults();
        }

        private void Start()
        {
            if (audioManager != null)
            {
                audioManager.Initialize(CurrentSave.musicVolume, CurrentSave.rainVolume, CurrentSave.sfxVolume);
            }

            if (decorationManager != null)
            {
                decorationManager.Initialize(database, CurrentSave);
            }

            if (stageVisuals != null)
            {
                stageVisuals.Initialize(database, decorationManager);
                stageVisuals.RefreshDecorations();
                stageVisuals.HideCustomerImmediate();
            }

            if (hudController != null)
            {
                hudController.Initialize(this);
                hudController.ShowTitleScreen(saveSystem != null && saveSystem.HasExistingSave() && CurrentSave.hasPlayedBefore, CurrentSave.currentNight);
            }

            SetState(GameState.Title);
            NotifyStatsChanged();
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
            {
                if (CurrentState != GameState.Title && hudController != null)
                {
                    hudController.ToggleSettingsFromShortcut();
                }
            }
        }

        public void StartNewGame()
        {
            audioManager?.PlayClick();
            CurrentSave = saveSystem != null ? saveSystem.ResetSave() : new SaveData();
            CurrentSave.hasPlayedBefore = true;
            SaveProgress();

            decorationManager?.Initialize(database, CurrentSave);
            stageVisuals?.RefreshDecorations();
            hudController?.HideTitleScreen();
            BeginNight(1);
        }

        public void ContinueGame()
        {
            audioManager?.PlayClick();
            CurrentSave.hasPlayedBefore = true;
            SaveProgress();

            hudController?.HideTitleScreen();
            BeginNight(CurrentSave.currentNight);
        }

        public void BeginNight(int nightNumber)
        {
            CurrentSave.currentNight = Mathf.Max(1, nightNumber);
            CurrentSave.hasPlayedBefore = true;
            SaveProgress();

            brewingSystem?.ClearCup();
            customerManager?.PrepareNight(database, CurrentSave.currentNight);
            hudController?.HideNightSummary();
            hudController?.ShowToast($"Đêm thứ {CurrentSave.currentNight} — Trời lại đổ mưa nhẹ...", 2.4f);

            NextCustomerOrEndNight();
        }

        public void AdvanceToNextNight()
        {
            audioManager?.PlayClick();
            BeginNight(CurrentSave.currentNight + 1);
        }

        private void NextCustomerOrEndNight()
        {
            if (customerManager == null || !customerManager.MoveToNextCustomer())
            {
                SetState(GameState.NightSummary);
                SaveProgress();
                hudController?.ShowNightSummary(
                    CurrentSave.currentNight,
                    customerManager != null ? customerManager.DrinksServedTonight : 0,
                    customerManager != null ? customerManager.PerfectOrdersTonight : 0,
                    customerManager != null ? customerManager.CoinsEarnedTonight : 0,
                    customerManager != null ? customerManager.DecoBonusEarnedTonight : 0
                );
                return;
            }

            NotifyNightProgress();
            if (_transitionRoutine != null) StopCoroutine(_transitionRoutine);
            _transitionRoutine = StartCoroutine(ArriveCustomerRoutine());
        }

        private IEnumerator ArriveCustomerRoutine()
        {
            SetState(GameState.CustomerArriving);
            brewingSystem?.ClearCup();
            hudController?.ClearOrderCard();

            var customer = customerManager.CurrentCustomer;
            var visit = customerManager.CurrentVisit;

            audioManager?.PlayBell();
            if (stageVisuals != null && customer != null)
            {
                yield return stageVisuals.ShowCustomerRoutine(customer);
            }
            else
            {
                yield return new WaitForSeconds(0.25f);
            }

            SetState(GameState.DialogueIntro);
            if (dialogueSystem != null && customer != null && visit != null)
            {
                dialogueSystem.StartDialogue(
                    customer.customerName,
                    customer.roleTitle,
                    customer.accentColor,
                    visit.introLines,
                    OnIntroDialogueCompleted
                );
            }
            else
            {
                OnIntroDialogueCompleted();
            }
        }

        private void OnIntroDialogueCompleted()
        {
            SetState(GameState.Brewing);
            var visit = customerManager?.CurrentVisit;
            if (visit != null && hudController != null)
            {
                string drinkName = visit.orderedRecipe != null ? visit.orderedRecipe.displayName : "Đồ uống ấm";
                string hint = !string.IsNullOrEmpty(visit.orderSummaryHint)
                    ? visit.orderSummaryHint
                    : (visit.orderedRecipe != null ? visit.orderedRecipe.hintText : string.Empty);
                hudController.ShowOrderCard(drinkName, hint);
            }
        }

        public void ServeCurrentDrink()
        {
            if (CurrentState != GameState.Brewing || brewingSystem == null || !brewingSystem.IsBrewed)
                return;

            var brewedRecipe = brewingSystem.BrewedRecipe;
            int decoBonus = decorationManager != null ? decorationManager.GetTotalTipBonus() : 0;
            var result = customerManager.EvaluateServe(brewedRecipe, decoBonus);

            CurrentSave.totalDrinksServed++;
            if (result.IsPerfect)
            {
                CurrentSave.totalPerfectOrders++;
            }

            bool unlockedNewRecipe = false;
            if (brewedRecipe != null && !CurrentSave.unlockedRecipeIds.Contains(brewedRecipe.id))
            {
                CurrentSave.unlockedRecipeIds.Add(brewedRecipe.id);
                unlockedNewRecipe = true;
            }

            AddCoins(result.TotalCoinsEarned);
            brewingSystem.ConsumeDrink();
            hudController?.ClearOrderCard();

            if (result.IsPerfect)
            {
                audioManager?.PlayServeGood();
                stageVisuals?.PlayCustomerHappyHop();
                hudController?.ShowToast($"+{result.TotalCoinsEarned} xu (Chuẩn vị!)", 2.3f);
            }
            else
            {
                audioManager?.PlayServeMiss();
                hudController?.ShowToast($"+{result.TotalCoinsEarned} xu (Chưa đúng món khách gọi)", 2.3f);
            }

            if (unlockedNewRecipe && brewedRecipe != null)
            {
                hudController?.ShowToast($"Mở khóa công thức: {brewedRecipe.displayName}!", 2.6f);
            }

            SaveProgress();
            SetState(GameState.DialogueReaction);

            var customer = customerManager.CurrentCustomer;
            if (dialogueSystem != null && customer != null)
            {
                dialogueSystem.StartDialogue(
                    customer.customerName,
                    customer.roleTitle,
                    customer.accentColor,
                    result.ReactionLines,
                    OnReactionDialogueCompleted
                );
            }
            else
            {
                OnReactionDialogueCompleted();
            }
        }

        private void OnReactionDialogueCompleted()
        {
            if (_transitionRoutine != null) StopCoroutine(_transitionRoutine);
            _transitionRoutine = StartCoroutine(CustomerLeaveAndContinueRoutine());
        }

        private IEnumerator CustomerLeaveAndContinueRoutine()
        {
            if (stageVisuals != null)
            {
                yield return stageVisuals.HideCustomerRoutine();
            }
            yield return new WaitForSeconds(0.2f);
            NextCustomerOrEndNight();
        }

        public void AddCoins(int amount)
        {
            if (amount <= 0) return;
            CurrentSave.coins += amount;
            audioManager?.PlayCoin();
            OnCoinsChanged?.Invoke(CurrentSave.coins);
        }

        public bool TrySpendCoins(int amount)
        {
            if (amount < 0 || CurrentSave.coins < amount)
                return false;

            CurrentSave.coins -= amount;
            OnCoinsChanged?.Invoke(CurrentSave.coins);
            SaveProgress();
            return true;
        }

        public void UpdateAudioSettings(float musicVol, float rainVol, float sfxVol)
        {
            CurrentSave.musicVolume = Mathf.Clamp01(musicVol);
            CurrentSave.rainVolume = Mathf.Clamp01(rainVol);
            CurrentSave.sfxVolume = Mathf.Clamp01(sfxVol);
            audioManager?.SetVolumes(CurrentSave.musicVolume, CurrentSave.rainVolume, CurrentSave.sfxVolume);
        }

        public void SaveProgress()
        {
            saveSystem?.Save(CurrentSave);
        }

        public void ResetProgressAndRestart()
        {
            if (_transitionRoutine != null)
            {
                StopCoroutine(_transitionRoutine);
                _transitionRoutine = null;
            }

            audioManager?.PlayClick();
            CurrentSave = saveSystem != null ? saveSystem.ResetSave() : new SaveData();
            CurrentSave.EnsureDefaults();
            decorationManager?.Initialize(database, CurrentSave);
            stageVisuals?.RefreshDecorations();
            stageVisuals?.HideCustomerImmediate();
            brewingSystem?.ClearCup();
            hudController?.ClearOrderCard();
            hudController?.HideNightSummary();
            hudController?.CloseAllModals();
            hudController?.ShowTitleScreen(false, 1);

            SetState(GameState.Title);
            NotifyStatsChanged();
        }

        public void NotifyStatsChanged()
        {
            OnCoinsChanged?.Invoke(CurrentSave != null ? CurrentSave.coins : 0);
            NotifyNightProgress();
        }

        private void NotifyNightProgress()
        {
            int night = CurrentSave != null ? CurrentSave.currentNight : 1;
            int idx = customerManager != null ? customerManager.CurrentCustomerNumber : 0;
            int total = customerManager != null ? customerManager.CustomersInNightCount : CustomerManager.CustomersPerNight;
            OnNightProgressChanged?.Invoke(night, idx, total);
        }

        private void SetState(GameState newState)
        {
            CurrentState = newState;
            OnStateChanged?.Invoke(newState);
        }

        private void ResolveMissingReferences()
        {
            if (saveSystem == null) saveSystem = FindAnyObjectByType<SaveSystem>();
            if (audioManager == null) audioManager = FindAnyObjectByType<AudioManager>();
            if (brewingSystem == null) brewingSystem = FindAnyObjectByType<BrewingSystem>();
            if (dialogueSystem == null) dialogueSystem = FindAnyObjectByType<DialogueSystem>();
            if (customerManager == null) customerManager = FindAnyObjectByType<CustomerManager>();
            if (decorationManager == null) decorationManager = FindAnyObjectByType<DecorationManager>();
            if (hudController == null) hudController = FindAnyObjectByType<CafeHUDController>();
            if (stageVisuals == null) stageVisuals = FindAnyObjectByType<CafeStageVisuals>();
        }
    }
}
