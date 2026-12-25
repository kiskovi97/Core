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

    internal class RequestRefreshOnInteractionObject : TriggerAction
    {
        public InteractionObject target;

        public override void Trigger()
        {
            target.RequestRefresh();
        }
    }
}
