using System;
using UnityEngine;

namespace Kiskovi.Core
{
    [Serializable]
    public class RequestRefreshOnInteractionObjectAction : IGameAction
    {
        [SerializeField]
        private InteractionObject target;

        public void Execute()
        {
            target.RequestRefresh();
        }
    }
}
