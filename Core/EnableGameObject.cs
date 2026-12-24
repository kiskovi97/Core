using UnityEngine;

namespace Kiskovi.Core
{
    internal class EnableGameObject : TriggerAction
    {
        public GameObject obj;
        public bool enable;

        public override void Trigger()
        {
            obj.SetActive(enable);
        }
    }
}
