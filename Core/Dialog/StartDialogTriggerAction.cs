using Kiskovi.Core;
using UnityEngine;
using Zenject;

namespace Kiskovi.Dialog
{
    public class StartDialogTriggerAction : TriggerAction
    {
        public DialogData dialogData;

        [Inject]
        private IDialogSystem system;

        public override void Trigger()
        {
            base.Trigger();
            system.StartDialog(dialogData);
        }
    }
}
