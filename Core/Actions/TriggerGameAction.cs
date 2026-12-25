using UnityEngine;

namespace Kiskovi.Core
{
    public class TriggerGameAction : MonoBehaviour
    {
        [SerializeReference, SubclassSelector]
        public IGameAction action;

        public void Trigger()
        {
            action?.Execute();
        }
    }
}
