using UnityEngine;
using Zenject;

namespace Kiskovi.Core
{
    public class TriggerGameAction : MonoBehaviour
    {
        [SerializeReference, SubclassSelector]
        public IGameAction action;

        [Inject]
        public void Inject(DiContainer container)
        {
            if (action != null)
                container.Inject(action);
        }

        public void Trigger()
        {
            action?.Execute();
        }
    }
}
