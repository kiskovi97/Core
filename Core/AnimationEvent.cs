using System;
using Kiskovi.Core;
using UnityEngine;
using Zenject;

namespace Kiskovi.Core
{
    [RequireComponent(typeof(Animator))]
    internal class AnimationEvent : MonoBehaviour
    {
        [Serializable]
        public struct ParameterEvents
        {
            public string name;

            [SerializeReference, SubclassSelector]
            public IGameAction action;
        }

        public ParameterEvents[] parameterEvents;

        [Inject]
        public void Inject(DiContainer container)
        {
            foreach (var parameter in parameterEvents)
                if (parameter.action != null)
                    container.Inject(parameter.action);
        }

        public void TriggerWIthParameter(string parameter)
        {
            foreach (var parameterEvent in parameterEvents)
            {
                if (parameterEvent.name == parameter)
                {
                    if (parameterEvent.action != null)
                        parameterEvent.action.Execute();
                }
            }
        }
    }
}
