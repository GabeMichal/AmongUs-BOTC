using System.Collections.Generic;

namespace BOTCMod.Characters
{
    internal class Vigormortis : Role
    {
        public Role LastKilled { get; set; }
        public List<byte> KeptAbility { get; set; }
        public bool HasAbility { get; set; }

        public Vigormortis() : base()
        {
            LastKilled = null;
            KeptAbility = [];
            HasAbility = true;
        }

        public override void Die()
        {
            HasAbility = false;
        }

        public override void AbilityHUD(HudManager __instance)
        {
            if (IsDrunk()) HasAbility = false;
            else HasAbility = true;
        }
    }
}
