using BOTCMod.CustomOptions;
using BOTCMod.Enums;

namespace BOTCMod.TroubleBrewing
{
    internal class Soldier : Role
    {
        public bool active;

        public Soldier() : base()
        {
            active = false;
            ImposterText = "Protect Yourself From Death";
            TaskText = "Protect yourself to avoid dying";
            MakeButton(text: "Shield", cooldown: AllOptions.SoldierCD.Get());
        }

        public void Shield(bool shield = false)
        {
            active = shield;
            this.Rpc(CustomRPCs.Shield, shield);
        }

        public override void MeetingEnd()
        {
            Shield();
        }

        public override void BPress()
        {
            Button.text = "Active";
            Button.MaxCooldown = AllOptions.SoldierActive.Get();
            Button.Cooldown = Button.MaxCooldown;
            Shield(true);
        }

        public override void AbilityHUD(HudManager __instance)
        {
            if (Button.Cooldown <= 0 && Button.text == "Active")
            {
                Button.text = "Shield";
                Button.MaxCooldown = AllOptions.SoldierCD.Get();
                Button.Cooldown = Button.MaxCooldown;
                Shield();
            }
            if (IsDrunk() && active) Shield();
        }
    }
}
