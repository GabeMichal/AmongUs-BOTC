using BOTCMod.CustomOptions;
using BOTCMod.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOTCMod.Characters
{
    internal class Goon : Role
    {
        public static bool Drunk { get; set; }
        public bool Alignment { get; set; }
        public bool Guarded { get; set; }

        public Goon() : base()
        {
            Alignment = true;
            Guarded = false;
            MakeButton(text: "Guard", cooldown: 10f);
        }

        public override void BPress()
        {
            Guarded = true;
            Button.text = "Active";
            Button.MaxCooldown = 5f;
            Button.Cooldown = Button.MaxCooldown;
            // this.Rpc(CustomRPCs.Guard);
        }

        public override void AbilityHUD(HudManager __instance)
        {
            if (Button.Cooldown <= 0 && Button.text == "Active")
            {
                Button.text = "Guard";
                Button.MaxCooldown = 10f;
                Button.Cooldown = Button.MaxCooldown;
                Guarded = false;
                // this.Rpc(CustomRPCs.UnGuard);
            }
            if (IsDrunk() && Guarded)
            {
                // this.Rpc(CustomRPCs.UnGuard);
                Guarded = false;
            }
        }

        public override void MeetingStart()
        {
            HudManager.Instance.Chat.AddChat(Owner.Player, "You will currently win with the " + (Alignment ? "Crewmates" : "Imposters"), false);
        }
    }
}
