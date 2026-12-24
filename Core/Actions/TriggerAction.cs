using UnityEngine;

namespace Kiskovi.Core
{
    public class TriggerAction : MonoBehaviour
    {
        public void TriggerThis() => Trigger();

        public virtual void Trigger() { }
    }
}
