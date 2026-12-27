using System;
using Zenject;

namespace Kiskovi.Core
{
    internal class MultiPlayerIdInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            var playerSlot = GetComponentInChildren<PlayerInputSlot>(true);
            if (playerSlot == null)
                throw new InvalidOperationException(
                    "MultiPlayerIdInstaller requires a PlayerInputSlot in its child hierarchy."
                );

            Container
                .Bind<PlayerId>()
                .WithId("PlayerId")
                .FromMethod(_ => playerSlot.PlayerId);
        }
    }
}
