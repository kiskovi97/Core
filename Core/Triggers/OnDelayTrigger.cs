using Kiskovi.Core;
using Zenject;
using System.Collections;
using UnityEngine;

namespace Kiskovi.Core
{
    internal class OnDelayTrigger : MonoBehaviour
    {
        public float delay;
        [SerializeField]
        private ActionList _actionActions = new();

        [Inject]
        private void InjectActions(DiContainer container)
        {
            _actionActions.Inject(container);
        }

        private void Start()
        {
            StartCoroutine(DelayTrigger());
        }

        private IEnumerator DelayTrigger()
        {
            yield return new WaitForSeconds(delay);
            _actionActions.Execute();
        }
    }
}
