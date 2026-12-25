using System;
using UnityEngine;

namespace Kiskovi.Core
{
    [Serializable]
    public class StartParticlesAction : IGameAction
    {
        [SerializeField]
        private ParticleTimer particleTimer;

        [SerializeField]
        private float time = 1f;

        public void Execute()
        {
            particleTimer.AddTime(time);
        }
    }
}
