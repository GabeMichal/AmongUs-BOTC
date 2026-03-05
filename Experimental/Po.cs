using System;

namespace BOTCMod.Characters
{
    internal class Po : Role
    {
        public int Charged { get; set; }
        public DateTime ManyKill { get; set; }

        public Po() : base()
        {
            Charged = 0;
            ManyKill = DateTime.MaxValue;
        }

        public override void MeetingEnd()
        {
            Charged = 0;
            ManyKill = DateTime.MaxValue;
        }

        public override void AbilityHUD(HudManager __instance)
        {
            if (Owner.KillCooldown <= 0f && Charged < 3) // TODO: Setting !
            {
                Charged++;
                Owner.KillCooldown = Owner.MaxCooldown; // TODO: Setting !
            }
            if ((DateTime.UtcNow-ManyKill).TotalSeconds > 10f)
            {
                Charged = 0;
                ManyKill = DateTime.MaxValue;
                Owner.KillCooldown = Owner.MaxCooldown;
            }
            __instance.KillButton.SetUsesRemaining(Charged);
        }
    }
}
