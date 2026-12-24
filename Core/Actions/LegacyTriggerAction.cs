using System;
using UnityEngine;

namespace Kiskovi.Core
{
    [Serializable]
    public sealed class LegacyTriggerAction : IGameAction
    {
        [SerializeField]
        private TriggerAction _target;

        public void Execute()
        {
            if (_target != null)
                _target.Trigger();
        }
    }
}
