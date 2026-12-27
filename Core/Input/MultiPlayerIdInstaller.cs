using System;
using System.Linq;
using Zenject;

namespace Kiskovi.Core
{
    internal class MultiPlayerIdInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            var playerId =
                MultiPlayerManager.Players.Count() > 1 ? PlayerId.Player2 : PlayerId.Player1;
            Container.Bind<PlayerId>().WithId("PlayerId").FromInstance(playerId);
        }
    }
}
