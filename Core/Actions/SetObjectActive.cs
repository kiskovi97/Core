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
}
