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
}
