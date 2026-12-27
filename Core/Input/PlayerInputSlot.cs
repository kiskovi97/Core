using System;
using UnityEngine;

namespace Kiskovi.Core
{
    public sealed class PlayerInputSlot : MonoBehaviour
    {
        public event Action Releasing;

        public PlayerId PlayerId { get; private set; }

        public PlayerId AssignedPlayerId { get; private set; }

        public bool IsAssigned { get; private set; }

        internal void Assign(PlayerId playerId)
        {
            if (IsAssigned)
                throw new InvalidOperationException("Player input slot is already assigned.");

            AssignedPlayerId = playerId;
            PlayerId = playerId;
            IsAssigned = true;
        }

        internal void SetPlayerId(PlayerId playerId)
        {
            if (!IsAssigned)
                throw new InvalidOperationException("Player input slot must be assigned before routing.");

            if (PlayerId == playerId)
                return;

            NotifyReleasing();
            PlayerId = playerId;
        }

        public void NotifyRemoving()
        {
            NotifyReleasing();
        }

        private void NotifyReleasing()
        {
            Releasing?.Invoke();
        }
    }
}
