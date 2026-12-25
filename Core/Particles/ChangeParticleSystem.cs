using System;
using UnityEngine;

namespace Kiskovi.Core
{
    [Serializable]
    public class ChangeParticleSystemAction : IGameAction
    {
        [SerializeField]
        private ParticleSystem myParticleSystem;

        [SerializeField]
        private ParticleSystemChange change;

        public enum ParticleSystemChange
        {
            Play,
            Stop,
        }

        public void Execute()
        {
            switch (change)
            {
                case ParticleSystemChange.Play:
                    myParticleSystem.Play();
                    break;
                case ParticleSystemChange.Stop:
                    myParticleSystem.Stop();
                    break;
            }
        }
    }

    internal class ChangeParticleSystem : TriggerAction
    {
        public ParticleSystem myParticleSystem;
        public ChangeParticleSystemAction.ParticleSystemChange change;

        public override void Trigger()
        {
            switch (change)
            {
                case ChangeParticleSystemAction.ParticleSystemChange.Play:
                    myParticleSystem.Play();
                    break;
                case ChangeParticleSystemAction.ParticleSystemChange.Stop:
                    myParticleSystem.Stop();
                    break;
            }
        }
    }
}
