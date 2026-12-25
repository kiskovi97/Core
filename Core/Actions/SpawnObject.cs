using System;
using UnityEngine;
using Zenject;

namespace Kiskovi.Core
{
    [Serializable]
    public class SpawnObjectAction : IGameAction
    {
        [SerializeField]
        private Transform target;

        [SerializeField]
        private GameObject prefab;

        [Inject]
        private DiContainer container;

        public void Execute()
        {
            if (container != null)
            {
                container.InstantiatePrefab(prefab, target.position, target.rotation, null);
            }
            else
            {
                UnityEngine.Object.Instantiate(prefab, target.position, target.rotation);
            }
        }
    }

    internal class SpawnObject : TriggerAction
    {
        public Transform target;
        public GameObject prefab;

        [Inject]
        private DiContainer container;

        public override void Trigger()
        {
            base.Trigger();

            if (container != null)
            {
                container.InstantiatePrefab(prefab, target.position, target.rotation, null);
            }
            else
            {
                Instantiate(prefab, target.position, target.rotation);
            }
        }
    }
}
