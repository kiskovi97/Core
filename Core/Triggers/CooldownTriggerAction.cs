using Kiskovi.Core;
using Zenject;
using UnityEngine;

namespace Kiskovi.Core
{
    internal class CooldownTriggerAction : TriggerAction
    {
        public float coolDown = 30;
        [SerializeField]
        private ActionList _onActivatedActions = new();

        [Inject]
        private void InjectActions(DiContainer container)
        {
            _onActivatedActions.Inject(container);
        }
        private float _coolDownTime;

        public override void Trigger()
        {
            base.Trigger();

            if (_coolDownTime > 0)
                return;

            _onActivatedActions.Execute();

            _coolDownTime = coolDown;
        }

        private void Update()
        {
            if (_coolDownTime > 0)
                _coolDownTime -= Time.deltaTime;
        }
    }
}
