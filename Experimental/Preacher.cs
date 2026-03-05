using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOTCMod.Characters
{
    internal class Preacher : Role
    {
        public HashSet<byte> NoAbility { get; set; }
        public bool HasAbility { get; set; }

        public Preacher() : base()
        {
            NoAbility = [];
            HasAbility = true;
            MakeButton(text: "Exorcise", canInteract: true);
        }

        public override void BPress()
        {
            if (Owner.IsCrewmate != Button.target.IsCrewmate)
            {
                NoAbility.Add(Button.target.Player.PlayerId);
                Button.target.HasAbility = false;
            }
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
