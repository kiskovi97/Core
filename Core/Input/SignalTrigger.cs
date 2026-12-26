using Kiskovi.Core;
using UnityEngine;
using Zenject;

namespace Kiskovi.Core
{
    internal class SignalTrigger<T> : MonoBehaviour
        where T : class
    {
        [Inject]
        private SignalBus _signalBus;

        [Inject(Id = "PlayerId")]
        private string _id;

        [SerializeField]
        private ActionList _onPressedActions = new();

        [Inject]
        private void InjectActions(DiContainer container)
        {
            _onPressedActions.Inject(container);
        }

        private void OnEnable()
        {
            _signalBus.SubscribeId<T>(_id, OnActionPressed);
        }

        private void OnDisable()
        {
            _signalBus.TryUnsubscribeId<T>(_id, OnActionPressed);
        }

        private void OnActionPressed()
        {
            _onPressedActions.Execute();
        }
    }
}
