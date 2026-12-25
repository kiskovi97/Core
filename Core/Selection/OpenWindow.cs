using System;
using UnityEngine;

namespace Kiskovi.Core
{
    [Serializable]
    public class OpenWindowAction : IGameAction
    {
        [SerializeField]
        private UIWindow window;

        public void Execute()
        {
            if (window != null)
                window.Open();
        }
    }

    internal class OpenWindow : TriggerAction
    {
        public UIWindow window;

        public override void Trigger()
        {
            if (window != null)
                window.Open();
        }
    }
}
