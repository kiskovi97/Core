namespace Kiskovi.Core
{
    internal class TeleportToAction : TriggerAction
    {
        public PlayerController character;
        public PlayerTeleportPoint teleportPoint;

        public override void Trigger()
        {
            character.transform.position = teleportPoint.targetPoint.position;
        }
    }
}
