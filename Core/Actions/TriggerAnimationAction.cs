using UnityEngine;

namespace Kiskovi.Core
{
    internal class TriggerAnimationAction : TriggerAction
    {
        public Animator animator;
        public string triggerName;

        public override void Trigger()
        {
            if (animator != null)
                animator.SetTrigger(triggerName);
        }
    }
}
