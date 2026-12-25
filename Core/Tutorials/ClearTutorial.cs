using Zenject;

namespace Kiskovi.Core
{
    public class ClearTutorialsAction : IGameAction
    {
        [Inject]
        private ITutorialManager _manager;

        public void Execute()
        {
            _manager.ClearTutorials();
        }
    }

    internal class ClearTutorial : TriggerAction
    {
        [Inject]
        private ITutorialManager _manager;

        public override void Trigger()
        {
            _manager.ClearTutorials();
        }
    }
}
