using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Kiskovi.Core
{
    internal class InputTrigger : MonoBehaviour
    {
        public InputActionReference inputActionRef;

        [SerializeField]
        private ActionList _onPressedActions = new();

        private InputAction _inputAction;

        [Inject]
        private void InjectActions(DiContainer container)
        {
            _onPressedActions.Inject(container);
        }

        private void Awake()
        {
            _inputAction = inputActionRef.action;
            _inputAction.Enable();
        }

        private void OnEnable()
        {
            _inputAction.performed += _inputAction_performed;
        }

        private void OnDisable()
        {
            _inputAction.performed -= _inputAction_performed;
        }

        private void _inputAction_performed(InputAction.CallbackContext obj)
        {
            OnActionPressed();
        }

        private void OnActionPressed()
        {
            _onPressedActions.Execute();
        }
    }
}
