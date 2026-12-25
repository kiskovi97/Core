using System;
using Zenject;

namespace Kiskovi.Core
{
    [Serializable]
    public class ResetSaveAndReloadSceneAction : IGameAction
    {
        [Inject]
        private IDatabaseManager databaseManager;

        [Inject]
        private SignalBus signalBus;

        public async void Execute()
        {
            await databaseManager.ClearAll();
            signalBus.TryFire(new ReloadSceneSignal());
        }
    }

    internal class ResetSaveAndReloadScene : TriggerAction
    {
        [Inject]
        private IDatabaseManager databaseManager;

        [Inject]
        private SignalBus signalBus;

        public override async void Trigger()
        {
            base.Trigger();
            await databaseManager.ClearAll();
            signalBus.TryFire(new ReloadSceneSignal());
        }
    }
}
