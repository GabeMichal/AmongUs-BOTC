using BOTCMod.Enums;

namespace BOTCMod.Characters
{
    internal class LilMonsta : Role
    {
        public static BOTCPlayer Holder { get; set; }

        public LilMonsta() : base()
        {
            TaskText = "If you see this, something's gone wrong!";
            ImposterText = "If you see this, something's gone wrong!";
            MakeButton(text: "Pass Lil Monsta", canInteract: true);
        }

        public override void BPress()
        {
            Holder.MaxCooldown *= 2f;
            //this.Rpc(CustomRPCs.MonstaPass, Button.target);
            Holder = Button.target;
        }
    }
}
