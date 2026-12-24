namespace Kiskovi.Core
{
    internal class CloseWindowAction : TriggerAction
    {
        public UIWindow window;

        public override void Trigger()
        {
            if (window != null)
                window.Close();
        }
    }
}
