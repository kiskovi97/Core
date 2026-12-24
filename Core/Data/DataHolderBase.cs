using System;
using UnityEngine;
using Zenject;

namespace Kiskovi.Core
{
    public class DataHolderBase : MonoBehaviour
    {
        [SerializeField]
        private ActionList _onItemChangedActions = new();

        public event Action OnChanged;
        public IData StoredData { get; protected set; }

        [Inject]
        protected virtual void InjectActions(DiContainer container)
        {
            _onItemChangedActions.Inject(container);
        }

        public virtual void SetData(IData itemData)
        {
            StoredData = itemData;

            OnChanged?.Invoke();

            _onItemChangedActions.Execute();
        }
    }
}
