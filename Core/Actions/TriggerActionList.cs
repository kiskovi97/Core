using UnityEngine;

namespace Kiskovi.Core
{
    internal class TriggerActionList : TriggerAction
    {
        public TriggerAction[] Actions;
        public bool triggerActionsOfChildren = true;

        public override void Trigger()
        {
            foreach (var action in Actions)
            {
                if (action != null)
                    action.Trigger();
            }

            if (triggerActionsOfChildren)
            {
                foreach (Transform trans in transform)
                {
                    var action = trans.GetComponent<TriggerAction>();
                    if (action != null)
                        action.Trigger();
                }
            }
        }
    }
}
