using System;
using UnityEngine;
using Zenject;

namespace Kiskovi.Core
{
    [Serializable]
    public class CompleteTutorialAction : IGameAction
    {
        [SerializeField]
        private TutorialReference _tutorial;

        [Inject]
        private ITutorialManager _manager;

        public void Execute()
        {
            _manager.CompleteTutorial(_tutorial);
        }
    }
}
