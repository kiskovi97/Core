using System;
using Kiskovi.Core;
using UnityEngine;
using Zenject;

namespace Kiskovi.Dialog
{
    [Serializable]
    public class StartDialogAction : IGameAction
    {
        [SerializeField]
        private DialogData _dialogData;

        [Inject]
        private IDialogSystem _dialogSystem;

        public void Execute()
        {
            _dialogSystem.StartDialog(_dialogData);
        }
    }

    public class StartDialogTrigger : TriggerAction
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
