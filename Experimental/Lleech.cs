namespace BOTCMod.Characters
{
    internal class Lleech : Role
    {
        public BOTCPlayer Host { get; set; }
        public bool Killable { get; set; }

        public Lleech() : base()
        {
            Host = null;
            Killable = false;
            MakeButton(text: "Host", canInteract: true);
        }

        public override void Die()
        {
            Host.Drinks--;
            Host = null;
            MakeButton(text: "Host", canInteract: true);
            Killable = false;
        }

        public override void AbilityHUD(HudManager __instance)
        {
            if (Killable && (Host == null || Host.IsDead))
            {
                PlayerControl.LocalPlayer.RpcMurderPlayer(PlayerControl.LocalPlayer, true);
            }
        }

        public override void BPress()
        {
            Host = Button.target;
            Host.Drinks++;
            Killable = true;
            Button = null;
        }
    }
}
