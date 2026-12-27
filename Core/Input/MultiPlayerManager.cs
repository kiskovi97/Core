using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Kiskovi.Core
{
    internal class MultiPlayerManager : MonoBehaviour
    {
        [SerializeField]
        private PlayerInputManager _playerInputManager;

        private readonly HashSet<PlayerInput> _players = new();

        public IEnumerable<PlayerInput> Players => _players;

        private void OnEnable()
        {
            if (_playerInputManager == null)
                return;

            _playerInputManager.onPlayerJoined += OnPlayerJoined;
            _playerInputManager.onPlayerLeft += OnPlayerLeft;
        }

        private void OnDisable()
        {
            if (_playerInputManager != null)
            {
                _playerInputManager.onPlayerJoined -= OnPlayerJoined;
                _playerInputManager.onPlayerLeft -= OnPlayerLeft;
            }

            _players.Clear();
        }

        private void OnPlayerJoined(PlayerInput playerInput)
        {
            if (playerInput == null)
                return;

            var slot = playerInput.GetComponent<PlayerInputSlot>();
            if (slot == null)
                throw new InvalidOperationException(
                    "Joined player prefab requires a PlayerInputSlot."
                );

            if (slot.IsAssigned)
            {
                _players.Add(playerInput);
                return;
            }

            if (_players.Count >= 2)
            {
                slot.NotifyRemoving();
                Destroy(playerInput.transform.root.gameObject);
                return;
            }

            var playerOneInUse = false;
            foreach (var player in _players)
            {
                var existingSlot = player.GetComponent<PlayerInputSlot>();
                if (existingSlot != null && existingSlot.AssignedPlayerId == PlayerId.Player1)
                {
                    playerOneInUse = true;
                    break;
                }
            }

            slot.Assign(playerOneInUse ? PlayerId.Player2 : PlayerId.Player1);
            _players.Add(playerInput);
        }

        private void OnPlayerLeft(PlayerInput playerInput)
        {
            if (playerInput != null)
                _players.Remove(playerInput);
        }
    }
}
