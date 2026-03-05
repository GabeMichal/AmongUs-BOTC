namespace BOTCMod.Characters
{
    internal class Assassin : Role
    {
        public Assassin() : base()
        {
            MakeButton(canInteract: true, text: "Assassinate", cooldown: 10f);
        }

        public override void BPress()
        {
            Button = null;
            if (IsDrunk()) return;
            Owner.Player.RpcMurderPlayer(Button.target.Player, true);
        }
    }
}
