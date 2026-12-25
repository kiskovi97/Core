using System;
using UnityEngine;

namespace Kiskovi.Core
{
    [Serializable]
    public class SetObjectActiveAction : IGameAction
    {
        [SerializeField]
        private GameObject[] objects;

        [SerializeField]
        private bool isActive;

        public void Execute()
        {
            foreach (var obj in objects)
            {
                obj.SetActive(isActive);
            }
        }
    }

    internal class SetObjectActive : TriggerAction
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
