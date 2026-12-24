using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Kiskovi.Core
{
    [Serializable]
    public sealed class ActionList
    {
        [SerializeReference, SubclassSelector]
        private IGameAction[] _actions = Array.Empty<IGameAction>();

        public bool HasActions
        {
            get
            {
                foreach (var action in _actions)
                    if (action != null)
                        return true;

                return false;
            }
        }

        public void Inject(DiContainer container)
        {
            foreach (var action in _actions)
                if (action != null)
                    container.Inject(action);
        }

        public void Execute()
        {
            foreach (var action in _actions)
                if (action != null)
                    action.Execute();
        }

        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            foreach (var action in _actions)
            {
                if (action == null)
                    continue;

                if (action is IAsyncGameAction asyncAction)
                    await asyncAction.ExecuteAsync(cancellationToken);
                else
                    action.Execute();
            }
        }
    }
}
