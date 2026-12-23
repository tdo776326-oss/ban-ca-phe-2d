using System;
using System.Collections;
using RainyCafe.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RainyCafe.Gameplay
{
    /// <summary>
    /// Hệ thống hội thoại gõ chữ từng ký tự (typewriter), hỗ trợ nhấn chuột hoặc Space/Enter để tiếp tục.
    /// </summary>
    public class DialogueSystem : MonoBehaviour
    {
        [SerializeField] private float charsPerSecond = 42f;
        [SerializeField] private AudioManager audioManager;

        private string[] _lines;
        private int _currentLineIndex;
        private bool _isActive;
        private bool _isTyping;
        private Coroutine _typingCoroutine;
        private Action _onFinished;

        public bool IsActive => _isActive;
        public bool IsTyping => _isTyping;

        public event Action<string, string, Color> OnDialogueStarted;
        public event Action<string> OnTextUpdated;
        public event Action OnLineCompleted;
        public event Action OnDialogueFinished;

        private void Awake()
        {
            if (audioManager == null)
            {
                audioManager = FindAnyObjectByType<AudioManager>();
            }
        }

        private void Update()
        {
            if (!_isActive) return;

            var kb = Keyboard.current;
            if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame))
            {
                HandleAdvanceInput();
            }
        }

        public void StartDialogue(string speaker, string role, Color accent, string[] lines, Action onFinished)
        {
            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
                _typingCoroutine = null;
            }

            _lines = (lines != null && lines.Length > 0) ? lines : new[] { "..." };
            _currentLineIndex = 0;
            _onFinished = onFinished;
            _isActive = true;
            _isTyping = false;

            OnDialogueStarted?.Invoke(speaker, role, accent);
            ShowCurrentLine();
        }

        public void HandleAdvanceInput()
        {
            if (!_isActive) return;

            if (_isTyping)
            {
                if (_typingCoroutine != null)
                {
                    StopCoroutine(_typingCoroutine);
                    _typingCoroutine = null;
                }
                _isTyping = false;
                OnTextUpdated?.Invoke(_lines[_currentLineIndex]);
                OnLineCompleted?.Invoke();
                return;
            }

            audioManager?.PlayClick();
            _currentLineIndex++;
            if (_currentLineIndex < _lines.Length)
            {
                ShowCurrentLine();
            }
            else
            {
                _isActive = false;
                var callback = _onFinished;
                _onFinished = null;
                OnDialogueFinished?.Invoke();
                callback?.Invoke();
            }
        }

        private void ShowCurrentLine()
        {
            string line = _lines[_currentLineIndex] ?? string.Empty;
            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
            }
            _typingCoroutine = StartCoroutine(TypeLineRoutine(line));
        }

        private IEnumerator TypeLineRoutine(string line)
        {
            _isTyping = true;
            OnTextUpdated?.Invoke(string.Empty);

            float delay = 1f / Mathf.Max(10f, charsPerSecond);
            for (int i = 1; i <= line.Length; i++)
            {
                OnTextUpdated?.Invoke(line.Substring(0, i));
                if (i % 3 == 1 && line[i - 1] != ' ')
                {
                    audioManager?.PlayTypeTick();
                }
                yield return new WaitForSeconds(delay);
            }

            _isTyping = false;
            _typingCoroutine = null;
            OnLineCompleted?.Invoke();
        }
    }
}
