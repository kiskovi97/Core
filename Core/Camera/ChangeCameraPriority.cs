using System;
using Unity.Cinemachine;
using UnityEngine;

namespace Kiskovi.Core
{
    [Serializable]
    public class ChangeCameraPriorityAction : IGameAction
    {
        [SerializeField]
        private CinemachineCamera virtualCamera;

        [SerializeField]
        private int priority;

        public void Execute()
        {
            if (virtualCamera != null)
            {
                virtualCamera.Priority = priority;
            }
        }
    }
}
