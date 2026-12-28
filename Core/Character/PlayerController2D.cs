using Kiskovi.Core;
using UnityEngine;
using Zenject;

namespace Kiskovi.Core
{
    public class PlayerController2D : PlayerControllerBase
    {
        public static PlayerController2D Instance;

        public Rigidbody2D rigidBody;
        public float speed = 1.0f;
        public bool isMultiFriendly;

        [SerializeField]
        private ActionList _onMovedActions = new();

        [SerializeField]
        private ActionList _onTeleportedActions = new();

        [Inject]
        private SignalBus signalBus;

        [Inject(Id = "PlayerId")]
        private PlayerId _id;

        public PlayerId Id => _id;

        [Inject]
        private void InjectActions(DiContainer container)
        {
            _onMovedActions.Inject(container);
            _onTeleportedActions.Inject(container);
        }

        public void TriggerTeleported()
        {
            _onTeleportedActions.Execute();
        }

        private Vector2 movement;

        public override Vector2 Movement => movement.normalized;

        private void OnEnable()
        {
            signalBus.SubscribeId<MoveSignal>(_id, OnMove);

            Instance = this;
        }

        private void OnDisable()
        {
            signalBus.TryUnsubscribeId<MoveSignal>(_id, OnMove);
            movement = Vector2.zero;
        }

        private void OnMove(MoveSignal signal)
        {
            movement = signal.value;
            if (movement.magnitude > 0f)
                _onMovedActions.Execute();
        }

        private void FixedUpdate()
        {
            if (Time.timeScale < 0.01)
                return;
            var move = new Vector2(movement.x, movement.y);
            rigidBody.AddForce(move * speed * rigidBody.linearDamping, ForceMode2D.Force);
            //rigidBody.AddForce(move * speed, ForceMode.Force);
        }
    }
}
