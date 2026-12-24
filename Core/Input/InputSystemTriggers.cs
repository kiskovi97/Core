using Kiskovi.Core;
using Zenject;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

namespace Kiskovi.Core
{
    internal class InputSystemTriggers : MonoBehaviour
    {
        [SerializeField]
        private ActionList _onAnyButtonpressedActions = new();

        [Inject]
        private void InjectActions(DiContainer container)
        {
            _onAnyButtonpressedActions.Inject(container);
        }

        private void OnEnable()
        {
            InputSystem.onAnyButtonPress.CallOnce(ctrl =>
                {
                    _onAnyButtonpressedActions.Execute();
                }
            );
        }
    }
}
