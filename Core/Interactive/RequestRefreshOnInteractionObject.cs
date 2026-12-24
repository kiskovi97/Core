namespace Kiskovi.Core
{
    internal class RequestRefreshOnInteractionObject : TriggerAction
    {
        public InteractionObject target;

        public override void Trigger()
        {
            target.RequestRefresh();
        }
    }
}
