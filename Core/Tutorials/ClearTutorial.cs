using System;
using Zenject;

namespace Kiskovi.Core
{
    [Serializable]
    public class ClearTutorialsAction : IGameAction
    {
        [Inject]
        private ITutorialManager _manager;

        public void Execute()
        {
            _manager.ClearTutorials();
        }
    }
}
