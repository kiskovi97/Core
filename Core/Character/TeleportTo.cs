using System;
using UnityEngine;

namespace Kiskovi.Core
{
    [Serializable]
    public class TeleportToAction : IGameAction
    {
        [SerializeField]
        private PlayerController character;

        [SerializeField]
        private PlayerTeleportPoint teleportPoint;

        public void Execute()
        {
            character.transform.position = teleportPoint.targetPoint.position;
        }
    }
}
