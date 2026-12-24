namespace Kiskovi.Core
{
    internal class OpenWindowAction : TriggerAction
    {
        public UIWindow window;

        public override void Trigger()
        {
            if (window != null)
                window.Open();
        }
    }
}
