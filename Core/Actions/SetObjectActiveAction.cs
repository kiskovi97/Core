using UnityEngine;

namespace Kiskovi.Core
{
    internal class SetObjectActiveAction : TriggerAction
    {
        public GameObject[] objects;

        public bool isActive;

        public override void Trigger()
        {
            foreach (var obj in objects)
            {
                obj.SetActive(isActive);
            }
        }
    }
}
