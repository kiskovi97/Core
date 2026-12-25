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

    public class SetAnimationTrigger : TriggerAction
    {
        public string trigger;
        public Animator animator;

        public override void Trigger()
        {
            if (animator != null)
                animator.SetTrigger(trigger);
        }
    }
}
