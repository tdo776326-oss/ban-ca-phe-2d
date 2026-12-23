using RainyCafe.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace RainyCafe.UI
{
    /// <summary>
    /// Khung hội thoại nhân vật và thẻ nhắc món khách đang đợi trong lúc pha chế.
    /// </summary>
    public class DialogueBoxUI : MonoBehaviour
    {
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private Image speakerBadge;
        [SerializeField] private Text speakerNameText;
        [SerializeField] private Text speakerRoleText;
        [SerializeField] private Text dialogueBodyText;
        [SerializeField] private Button advanceButton;
        [SerializeField] private Text advanceLabel;

        [Header("Persistent Order Card (Hiện khi đang pha chế)")]
        [SerializeField] private GameObject orderCardRoot;
        [SerializeField] private Text orderDrinkTitleText;
        [SerializeField] private Text orderHintText;

        private DialogueSystem _dialogueSystem;

        public void Configure(
            GameObject panel,
            Image badge,
            Text speakerName,
            Text speakerRole,
            Text bodyText,
            Button nextButton,
            Text nextLabel,
            GameObject orderRoot,
            Text orderTitle,
            Text orderHint)
        {
            dialoguePanel = panel;
            speakerBadge = badge;
            speakerNameText = speakerName;
            speakerRoleText = speakerRole;
            dialogueBodyText = bodyText;
            advanceButton = nextButton;
            advanceLabel = nextLabel;
            orderCardRoot = orderRoot;
            orderDrinkTitleText = orderTitle;
            orderHintText = orderHint;
        }

        public void Initialize(DialogueSystem dialogueSystem)
        {
            if (_dialogueSystem != null)
            {
                _dialogueSystem.OnDialogueStarted -= HandleStarted;
                _dialogueSystem.OnTextUpdated -= HandleTextUpdated;
                _dialogueSystem.OnLineCompleted -= HandleLineCompleted;
                _dialogueSystem.OnDialogueFinished -= HandleFinished;
            }

            _dialogueSystem = dialogueSystem;
            if (_dialogueSystem != null)
            {
                _dialogueSystem.OnDialogueStarted += HandleStarted;
                _dialogueSystem.OnTextUpdated += HandleTextUpdated;
                _dialogueSystem.OnLineCompleted += HandleLineCompleted;
                _dialogueSystem.OnDialogueFinished += HandleFinished;
            }

            if (advanceButton != null)
            {
                advanceButton.onClick.RemoveAllListeners();
                advanceButton.onClick.AddListener(() => _dialogueSystem?.HandleAdvanceInput());
            }

            if (dialoguePanel != null) dialoguePanel.SetActive(false);
            if (orderCardRoot != null) orderCardRoot.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_dialogueSystem != null)
            {
                _dialogueSystem.OnDialogueStarted -= HandleStarted;
                _dialogueSystem.OnTextUpdated -= HandleTextUpdated;
                _dialogueSystem.OnLineCompleted -= HandleLineCompleted;
                _dialogueSystem.OnDialogueFinished -= HandleFinished;
            }
        }

        public void ShowOrderCard(string drinkName, string hint)
        {
            if (orderCardRoot != null) orderCardRoot.SetActive(true);
            if (orderDrinkTitleText != null)
            {
                orderDrinkTitleText.text = $"Khách gọi: {drinkName}";
                VietnameseFontProvider.ApplyToText(orderDrinkTitleText);
            }
            if (orderHintText != null)
            {
                orderHintText.text = hint;
                VietnameseFontProvider.ApplyToText(orderHintText);
            }
        }

        public void ClearOrderCard()
        {
            if (orderCardRoot != null) orderCardRoot.SetActive(false);
        }

        private void HandleStarted(string speaker, string role, Color accent)
        {
            if (dialoguePanel != null) dialoguePanel.SetActive(true);
            if (speakerBadge != null) speakerBadge.color = accent;
            if (speakerNameText != null)
            {
                speakerNameText.text = speaker;
                VietnameseFontProvider.ApplyToText(speakerNameText);
            }
            if (speakerRoleText != null)
            {
                speakerRoleText.text = role;
                VietnameseFontProvider.ApplyToText(speakerRoleText);
            }
            if (advanceLabel != null)
            {
                advanceLabel.text = "Bỏ qua ▶";
                VietnameseFontProvider.ApplyToText(advanceLabel);
            }
        }

        private void HandleTextUpdated(string visibleText)
        {
            if (dialogueBodyText != null)
            {
                dialogueBodyText.text = visibleText;
                VietnameseFontProvider.ApplyToText(dialogueBodyText);
            }
        }

        private void HandleLineCompleted()
        {
            if (advanceLabel != null)
            {
                advanceLabel.text = "Tiếp tục ▶";
                VietnameseFontProvider.ApplyToText(advanceLabel);
            }
        }

        private void HandleFinished()
        {
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
        }
    }
}
