using System;
using UnityEngine;

namespace Kiskovi.Core
{
    [Serializable]
    public sealed class AnimatorTriggerAction : IGameAction
    {
        [SerializeField]
        private Animator _animator;

        [SerializeField]
        private string _triggerName;

        public void Execute()
        {
            if (_animator != null)
                _animator.SetTrigger(_triggerName);
        }
    }
}
