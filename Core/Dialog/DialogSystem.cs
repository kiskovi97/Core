using System;
using UnityEngine;
using UnityEngine.InputSystem.Utilities;
using Zenject;

namespace Kiskovi.Core
{
    public interface IDialogSystem
    {
        bool isDialogActive { get; }
        DialogLine? CurrentDialogLine { get; }
        float LineProgress { get; }
        float TextRevealProgress { get; }
        void StartDialog(DialogData dialog, bool restart = false);
        void EndDialog(bool triggerEnding = false);
        void SkipNextLine();
        event Action<DialogData, bool> onDialogEnd;
        event Action<DialogSpeaker> DialogStarted;
        event Action<DialogSpeaker> DialogEnded;
        event Action<DialogSpeaker> SpeakerChanged;
    }

    internal class DialogSystem : ITickable, IDialogSystem
    {
        public static readonly float SECOND_PER_CHARACTER = 0.1f;
        public static readonly float WAIT_TIME_AFTER_END = 1f;
        public static readonly float MIN_TIMER = 1f;
        public event Action<DialogData, bool> onDialogEnd;
        public event Action<DialogSpeaker> DialogStarted;
        public event Action<DialogSpeaker> DialogEnded;
        public event Action<DialogSpeaker> SpeakerChanged;

        private SignalBus _signalBus;

        private DialogData _currentDialog;
        private int _dialogIndex = 0;
        private float _dialogTimer = 0f;
        private bool _showFull = false;
        private float _textRevealSpeed = 1f;

        public bool isDialogActive => _currentDialog != null;
        public DialogLine? CurrentDialogLine
        {
            get
            {
                if (!isDialogActive)
                    return null;
                if (_dialogIndex >= _currentDialog.Lines.Count)
                    return null;
                return _currentDialog.Lines[_dialogIndex];
            }
        }

        public float LineProgress
        {
            get
            {
                var line = CurrentDialogLine;
                if (line == null)
                    return 0f;
                var duration = CalculateDuration(line.Value);
                return _showFull ? 1f : Mathf.Max(0, duration - _dialogTimer) / duration;
            }
        }

        public float TextRevealProgress => Mathf.Clamp01(LineProgress * _textRevealSpeed);

        public DialogSystem(SignalBus signalBus, float textRevealSpeed)
        {
            _signalBus = signalBus;
            _textRevealSpeed = Mathf.Max(0.01f, textRevealSpeed);
            _signalBus.Subscribe<UIInteractions.SkipDialogSignal>(SkipNextLine);
        }

        public void StartDialog(DialogData dialog, bool restart = false)
        {
            if (dialog == null)
            {
                EndDialog();
                return;
            }

            if (!restart && _currentDialog == dialog)
                return;

            if (_currentDialog != null)
                EndDialog();

            _currentDialog = dialog;
            _dialogIndex = 0;

            var line = CurrentDialogLine;
            if (line != null)
            {
                _dialogTimer = CalculateDuration(line.Value);
            }
            else
            {
                _dialogTimer = 0f;
            }
            _showFull = false;
            DialogStarted?.Invoke(_currentDialog.mainSpeaker);
        }

        public void EndDialog(bool triggerEnding = false)
        {
            if (triggerEnding && _currentDialog != null)
            {
                switch (_currentDialog.endDialogEvent)
                {
                    case EndDialogEvent.EndGame:
                        _signalBus.TryFire(
                            new SceneLoadRequestSignal()
                            {
                                scene = SceneEnum.End_Credits,
                                force = false,
                                delayTime = 0f,
                            }
                        );
                        break;
                    case EndDialogEvent.StartMenu:
                        _signalBus.TryFire(
                            new SceneLoadRequestSignal()
                            {
                                scene = SceneEnum.Start_Menu,
                                force = false,
                                delayTime = 0f,
                            }
                        );
                        break;
                }
            }
            if (_currentDialog != null)
            {
                DialogEnded?.Invoke(_currentDialog.mainSpeaker);
                onDialogEnd?.Invoke(_currentDialog, triggerEnding);
            }
            _currentDialog = null;
            _dialogIndex = 0;
            _dialogTimer = 0f;
            _showFull = false;
        }

        public void SkipNextLine()
        {
            if (_showFull)
                _dialogTimer = -WAIT_TIME_AFTER_END;
            else
                _showFull = true;
        }

        public void Tick()
        {
            if (_currentDialog == null)
                return;

            if (_dialogTimer <= -WAIT_TIME_AFTER_END)
            {
                _dialogIndex++;
                if (_dialogIndex < _currentDialog.Lines.Count)
                {
                    var line = _currentDialog.Lines[_dialogIndex];
                    _dialogTimer = CalculateDuration(line);
                    _showFull = false;
                    SpeakerChanged?.Invoke(line.speaker);
                }
                else
                {
                    EndDialog(true);
                }
            }
            else
            {
                _dialogTimer -= UnityEngine.Time.unscaledDeltaTime;
            }
        }

        private float CalculateDuration(DialogLine line)
        {
            int charCount = line.text.GetLocalizedString().Length;
            return Math.Max(MIN_TIMER, charCount * SECOND_PER_CHARACTER);
        }
    }
}
