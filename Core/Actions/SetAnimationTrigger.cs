using System;
using UnityEngine;

namespace Kiskovi.Core
{
    [Serializable]
    public class SetAnimationTriggerAction : IGameAction
    {
        [SerializeField]
        private Animator animator;

        [SerializeField]
        private string trigger;

        public void Execute()
        {
            if (animator != null)
                animator.SetTrigger(trigger);
        }
    }
}
