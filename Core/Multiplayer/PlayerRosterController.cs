using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Kiskovi.Core
{
    public sealed class PlayerRosterController : MonoBehaviour
    {
        [Inject]
        private ISettingsTable _settings;

        private PlayerInputManager _playerInputManager;

        [SerializeField]
        private GameObject _playerOneRoot;

        [SerializeField]
        private GameObject _playerTwoRoot;

        [SerializeField]
        private Camera _playerOneCamera;

        [SerializeField]
        private Camera _playerTwoCamera;
        private Vector3 _playerTwoStartPosition;
        private bool _isMultiplayer;
        private bool _hasAppliedMode;

        public event Action<bool> ModeChanged;
        public event Action<GameObject> PlayerPositionReset;

        public bool IsMultiplayer => _isMultiplayer;

        private void Awake()
        {
            _playerInputManager = FindFirstObjectByType<PlayerInputManager>();

            if (_playerInputManager == null)
                Debug.LogError("PlayerRosterController could not find a PlayerInputManager.", this);

            if (_playerTwoRoot != null)
            {
                _playerTwoStartPosition = _playerTwoRoot.transform.position;
            }

            if (_playerInputManager != null)
            {
                _playerInputManager.onPlayerJoined += OnPlayerJoined;
                _playerInputManager.onPlayerLeft += OnPlayerLeft;
            }
            OnValuesChanged();
        }

        private void OnDestroy()
        {
            if (_playerInputManager != null)
            {
                _playerInputManager.onPlayerJoined -= OnPlayerJoined;
                _playerInputManager.onPlayerLeft -= OnPlayerLeft;
            }
        }

        private void OnEnable()
        {
            _settings.onValuesChanged += OnValuesChanged;
            OnValuesChanged();
        }

        private void OnDisable()
        {
            _settings.onValuesChanged -= OnValuesChanged;
        }

        private void OnValuesChanged()
        {
            SetMultiplayer(_settings.IsMultiplayer);
        }

        public void SetMultiplayer(bool multiplayer)
        {
            if (_hasAppliedMode && _isMultiplayer == multiplayer)
                return;

            _isMultiplayer = multiplayer;
            _hasAppliedMode = true;

            foreach (var playerInput in PlayerInput.all)
            {
                var slot = playerInput.GetComponent<PlayerInputSlot>();
                if (slot != null && slot.IsAssigned)
                    slot.SetPlayerId(multiplayer ? slot.AssignedPlayerId : PlayerId.Player1);
            }

            if (_playerInputManager != null)
                _playerInputManager.EnableJoining();

            if (_playerTwoRoot != null)
            {
                if (multiplayer)
                {
                    _playerTwoRoot.transform.position = _playerTwoStartPosition;
                    _playerTwoRoot.SetActive(true);
                    PlayerPositionReset?.Invoke(_playerTwoRoot);
                }
                else
                {
                    _playerTwoRoot.SetActive(false);
                }
            }

            SetCameraViewports(multiplayer);
            ModeChanged?.Invoke(multiplayer);
        }

        private void OnPlayerJoined(PlayerInput playerInput)
        {
            var slot = playerInput.GetComponent<PlayerInputSlot>();
            if (slot == null || !slot.IsAssigned)
                return;

            slot.SetPlayerId(_isMultiplayer ? slot.AssignedPlayerId : PlayerId.Player1);

            if (!_isMultiplayer || slot.AssignedPlayerId != PlayerId.Player2)
                return;

            if (_playerTwoRoot == null)
                return;

            _playerTwoRoot.transform.position = _playerTwoStartPosition;
            _playerTwoRoot.SetActive(true);
            PlayerPositionReset?.Invoke(_playerTwoRoot);
        }

        private void OnPlayerLeft(PlayerInput playerInput)
        {
            var slot = playerInput.GetComponent<PlayerInputSlot>();
            if (slot != null)
                slot.NotifyRemoving();

            if (_playerInputManager != null)
                _playerInputManager.EnableJoining();
        }

        private void SetCameraViewports(bool multiplayer)
        {
            SetCameraViewport(_playerOneCamera, 0f, multiplayer ? 0.5f : 1f);
            SetCameraViewport(_playerTwoCamera, 0.5f, 0.5f);
        }

        private static void SetCameraViewport(Camera camera, float x, float width)
        {
            if (camera == null)
                return;

            var rect = camera.rect;
            rect.x = x;
            rect.width = width;
            camera.rect = rect;
        }
    }
}
