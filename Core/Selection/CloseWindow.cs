using System;
using UnityEngine;

namespace Kiskovi.Core
{
    [Serializable]
    public class CloseWindowAction : IGameAction
    {
        [SerializeField]
        private UIWindow window;

        public void Execute()
        {
            if (window != null)
                window.Close();
        }
    }

    internal class CloseWindow : TriggerAction
    {
        public UIWindow window;

        public override void Trigger()
        {
            if (window != null)
                window.Close();
        }
    }
}
