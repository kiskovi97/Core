using System;
using UnityEngine;
using Zenject;

namespace Kiskovi.Core
{
    [Serializable]
    public class LoadSceneAction : IGameAction
    {
        [SerializeField]
        private SceneEnum index;

        [SerializeField]
        private bool force = false;

        [SerializeField]
        private float delayTime = 0f;

        [Inject]
        private SignalBus _signalBus;

        public void Execute()
        {
            _signalBus.TryFire(
                new SceneLoadRequestSignal()
                {
                    scene = index,
                    force = force,
                    delayTime = delayTime,
                }
            );
        }
    }

    public class LoadScene : TriggerAction
    {
        public SceneEnum index;
        public bool force = false;
        public float delayTime = 0f;

        [Inject]
        private SignalBus _signalBus;

        public override void Trigger()
        {
            _signalBus.TryFire(
                new SceneLoadRequestSignal()
                {
                    scene = index,
                    force = force,
                    delayTime = delayTime,
                }
            );
        }
    }
}
