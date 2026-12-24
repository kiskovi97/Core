namespace Kiskovi.Core
{
    internal class StartParticlesAction : TriggerAction
    {
        public ParticleTimer particleTimer;
        public float time = 1f;

        public override void Trigger()
        {
            particleTimer.AddTime(time);
        }
    }
}
