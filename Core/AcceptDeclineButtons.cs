using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Kiskovi.Core
{
    internal class AcceptDeclineButtons : MonoBehaviour
    {
        [SerializeField]
        private Button acceptButton;

        [SerializeField]
        private Button cancelButton;

        [SerializeField]
        private ActionList _onAcceptActions = new();

        [SerializeField]
        private ActionList _onDeclineActions = new();
        private UIPanel parent;

        [Inject]
        private SignalBus signalBus;

        [Inject]
        private void InjectActions(DiContainer container)
        {
            _onAcceptActions.Inject(container);
            _onDeclineActions.Inject(container);
        }

        private void Awake()
        {
            parent = GetComponentInParent<UIPanel>();
        }

        private void OnEnable()
        {
            signalBus.Subscribe<UIInteractions.AcceptSignal>(OnAccept);
            signalBus.Subscribe<UIInteractions.DeclineSignal>(OnDecline);
        }

        private void OnDisable()
        {
            signalBus.TryUnsubscribe<UIInteractions.AcceptSignal>(OnAccept);
            signalBus.TryUnsubscribe<UIInteractions.DeclineSignal>(OnDecline);
        }

        public void OnAccept()
        {
            if (
                acceptButton != null
                && acceptButton.isActiveAndEnabled
                && acceptButton.interactable
                && (parent == null || parent.isInFront)
            )
                acceptButton.onClick.Invoke();
            _onAcceptActions.Execute();
        }

        public void OnDecline()
        {
            if (
                cancelButton != null
                && cancelButton.isActiveAndEnabled
                && cancelButton.interactable
                && (parent == null || parent.isInFront)
            )
                cancelButton.onClick.Invoke();
            _onDeclineActions.Execute();
        }
    }
}
