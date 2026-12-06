using Zenject;

namespace Kiskovi.Core
{
    public class DialogInstaller : Installer<float, DialogInstaller>
    {
        private readonly float _textRevealSpeed;

        public DialogInstaller(float textRevealSpeed)
        {
            _textRevealSpeed = textRevealSpeed;
        }

        public override void InstallBindings()
        {
            Container
                .BindInterfacesAndSelfTo<DialogSystem>()
                .AsSingle()
                .WithArguments(_textRevealSpeed)
                .NonLazy();
        }
    }
}
