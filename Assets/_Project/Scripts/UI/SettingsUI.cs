using RainyCafe.Core;
using UnityEngine;
using UnityEngine.UI;

namespace RainyCafe.UI
{
    /// <summary>
    /// Bảng cài đặt âm lượng, lưu tiến độ JSON thủ công và đặt lại dữ liệu.
    /// </summary>
    public class SettingsUI : MonoBehaviour
    {
        [SerializeField] private Button closeButton;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider rainSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Button saveNowButton;
        [SerializeField] private Button resetSaveButton;
        [SerializeField] private Text resetButtonLabel;
        [SerializeField] private Text statusNoteText;

        private GameManager _gameManager;
        private bool _confirmResetArmed;
        private bool _isBindingSliders;

        public void Configure(
            Button closeBtn,
            Slider music,
            Slider rain,
            Slider sfx,
            Button saveBtn,
            Button resetBtn,
            Text resetLabel,
            Text noteText)
        {
            closeButton = closeBtn;
            musicSlider = music;
            rainSlider = rain;
            sfxSlider = sfx;
            saveNowButton = saveBtn;
            resetSaveButton = resetBtn;
            resetButtonLabel = resetLabel;
            statusNoteText = noteText;
        }

        public void Initialize(GameManager gameManager)
        {
            _gameManager = gameManager;

            if (closeButton != null)
            {
                closeButton.onClick.RemoveAllListeners();
                closeButton.onClick.AddListener(Close);
            }

            if (musicSlider != null)
            {
                musicSlider.onValueChanged.RemoveAllListeners();
                musicSlider.onValueChanged.AddListener(_ => OnVolumeChanged());
            }
            if (rainSlider != null)
            {
                rainSlider.onValueChanged.RemoveAllListeners();
                rainSlider.onValueChanged.AddListener(_ => OnVolumeChanged());
            }
            if (sfxSlider != null)
            {
                sfxSlider.onValueChanged.RemoveAllListeners();
                sfxSlider.onValueChanged.AddListener(_ => OnVolumeChanged());
            }

            if (saveNowButton != null)
            {
                saveNowButton.onClick.RemoveAllListeners();
                saveNowButton.onClick.AddListener(OnSaveNowClicked);
            }

            if (resetSaveButton != null)
            {
                resetSaveButton.onClick.RemoveAllListeners();
                resetSaveButton.onClick.AddListener(OnResetClicked);
            }

            gameObject.SetActive(false);
        }

        public void Open()
        {
            _gameManager?.AudioManager?.PlayClick();
            _confirmResetArmed = false;
            ResetResetLabel();

            if (_gameManager != null && _gameManager.CurrentSave != null)
            {
                _isBindingSliders = true;
                if (musicSlider != null) musicSlider.value = _gameManager.CurrentSave.musicVolume;
                if (rainSlider != null) rainSlider.value = _gameManager.CurrentSave.rainVolume;
                if (sfxSlider != null) sfxSlider.value = _gameManager.CurrentSave.sfxVolume;
                _isBindingSliders = false;
            }

            if (statusNoteText != null && _gameManager?.SaveSystem != null)
            {
                statusNoteText.text = $"File lưu JSON: {_gameManager.SaveSystem.SaveFilePath}";
                VietnameseFontProvider.ApplyToText(statusNoteText);
            }

            gameObject.SetActive(true);
        }

        public void Close()
        {
            _gameManager?.AudioManager?.PlayClick();
            _gameManager?.SaveProgress();
            gameObject.SetActive(false);
        }

        private void OnVolumeChanged()
        {
            if (_isBindingSliders || _gameManager == null) return;

            float m = musicSlider != null ? musicSlider.value : 0.35f;
            float r = rainSlider != null ? rainSlider.value : 0.55f;
            float s = sfxSlider != null ? sfxSlider.value : 0.75f;
            _gameManager.UpdateAudioSettings(m, r, s);
        }

        private void OnSaveNowClicked()
        {
            _gameManager?.AudioManager?.PlayClick();
            _gameManager?.SaveProgress();
            if (statusNoteText != null)
            {
                statusNoteText.text = "Đã lưu tiến độ vào file JSON thành công!";
                VietnameseFontProvider.ApplyToText(statusNoteText);
            }
        }

        private void OnResetClicked()
        {
            _gameManager?.AudioManager?.PlayClick();
            if (!_confirmResetArmed)
            {
                _confirmResetArmed = true;
                if (resetButtonLabel != null)
                {
                    resetButtonLabel.text = "Bấm lần nữa để xác nhận xóa!";
                    VietnameseFontProvider.ApplyToText(resetButtonLabel);
                }
                return;
            }

            _confirmResetArmed = false;
            ResetResetLabel();
            _gameManager?.ResetProgressAndRestart();
        }

        private void ResetResetLabel()
        {
            if (resetButtonLabel != null)
            {
                resetButtonLabel.text = "Xóa dữ liệu & Chơi lại";
                VietnameseFontProvider.ApplyToText(resetButtonLabel);
            }
        }
    }
}
