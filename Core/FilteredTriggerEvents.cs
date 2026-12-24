using Kiskovi.Core;
using Zenject;
using UnityEngine;

namespace Kiskovi.Core
{
    internal class FilteredTriggerEvents : MonoBehaviour
    {
        public bool onlyNonTrigger;
        public string filterTag;

        [SerializeField]
        private ActionList _onTriggerEnterActions = new();
        [SerializeField]
        private ActionList _onTriggerExitActions = new();

        [Inject]
        private void InjectActions(DiContainer container)
        {
            _onTriggerEnterActions.Inject(container);
            _onTriggerExitActions.Inject(container);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (
                (string.IsNullOrEmpty(filterTag) || collision.gameObject.CompareTag(filterTag))
                && (!onlyNonTrigger || !collision.isTrigger)
            )
            {
                _onTriggerEnterActions.Execute();
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (
                (string.IsNullOrEmpty(filterTag) || collision.gameObject.CompareTag(filterTag))
                && (!onlyNonTrigger || !collision.isTrigger)
            )
            {
                _onTriggerExitActions.Execute();
            }
        }
    }
}
