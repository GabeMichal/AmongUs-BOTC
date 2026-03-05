using BOTCMod.CustomOptions;
using BOTCMod.Enums;
using HarmonyLib;
using System;
using System.Linq;

namespace BOTCMod.TroubleBrewing
{
    internal class Poisoner : Role
    {
        public BOTCPlayer poisoned { get; set; }

        public Poisoner() : base()
        {
            poisoned = null;
            ImposterText = "Poison The Crew And Disable Their Abilities";
            TaskText = "Poison players so their abilities stop working";
            MakeButton(text: "Poison", canInteract: true, cooldown: AllOptions.PoisonerCD.Get(), skip: p => !p.IsCrewmate);
        }

        public void Poison(BOTCPlayer target = null)
        {
            if (target == null) poisoned.Drinks--;
            else target.Drinks++;
            poisoned = target;
            this.Rpc(CustomRPCs.Poison, target);
        }

        public override void Die()
        {
            Poison();
            Button.text = "Poison";
            Button.MaxCooldown = AllOptions.PoisonerCD.Get();
            Button.Cooldown = Button.MaxCooldown;
        }

        public override void MeetingEnd()
        {
            Poison();
        }

        public override void BPress()
        {
            Button.text = "Active";
            Button.MaxCooldown = AllOptions.PoisonerActive.Get();
            Button.Cooldown = Button.MaxCooldown;
            Poison(Button.target);
        }

        public override void AbilityHUD(HudManager __instance)
        {
            if (Button.Cooldown <= 0 && Button.text == "Active")
            {
                Button.text = "Poison";
                Button.MaxCooldown = AllOptions.PoisonerCD.Get();
                Button.Cooldown = Button.MaxCooldown;
                Poison();
            }
            if (IsDrunk() && poisoned != null) Poison();
        }
    }
}
