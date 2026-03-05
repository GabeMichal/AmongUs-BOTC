using BOTCMod.CustomOptions;
using BOTCMod.Enums;
using HarmonyLib;

namespace BOTCMod.TroubleBrewing
{
    internal class Monk : Role
    {
        public BOTCPlayer Protected { get; set; }

        public Monk() : base()
        {
            Protected = null;
            ImposterText = "Protect Players From Death";
            TaskText = "Protect players so they cannot be killed";
            MakeButton(text: "Protect", canInteract: true, cooldown: AllOptions.MonkCD.Get(), range: AllOptions.MonkRange.Get());
        }

        public void Protect(BOTCPlayer target = null)
        {
            Protected = target;
            this.Rpc(CustomRPCs.Protect, target);
        }

        public override void MeetingEnd()
        {
            Protect();
        }

        public override void BPress()
        {
            Button.text = "Active";
            Button.MaxCooldown = AllOptions.MonkActiveTime.Get();
            Button.Cooldown = Button.MaxCooldown;
            Protect(Button.target);
        }

        public override void AbilityHUD(HudManager __instance)
        {
            if (Button.Cooldown <= 0 && Button.text == "Active")
            {
                Button.text = "Protect";
                Button.MaxCooldown = AllOptions.MonkCD.Get();
                Button.Cooldown = Button.MaxCooldown;
                Protect();
            }
            if (IsDrunk() && Protected != null) Protect();
        }
    }
}
