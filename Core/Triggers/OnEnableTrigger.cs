using UnityEngine;
using Zenject;

namespace Kiskovi.Core
{
    internal class OnEnableTrigger : MonoBehaviour
    {
        [SerializeField]
        private ActionList _actionActions = new();
        public bool onlyReEnable;
        public bool onlyWhenTimeIsOn;

        private bool disabledOnce;

        private bool triggered;

        [Inject]
        private void InjectActions(DiContainer container)
        {
            _actionActions.Inject(container);
        }

        private void OnEnable()
        {
            if (!onlyReEnable || disabledOnce)
                if (!onlyWhenTimeIsOn || Time.timeScale > 0.1f)
                    _actionActions.Execute();
        }

        private void Update()
        {
            if (!triggered && onlyWhenTimeIsOn && Time.timeScale > 0.1f)
            {
                triggered = true;
                _actionActions.Execute();
            }
        }

        private void OnDisable()
        {
            triggered = false;
            disabledOnce = true;
        }
    }
}
