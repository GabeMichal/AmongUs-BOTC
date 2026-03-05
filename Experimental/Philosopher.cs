using System.Collections.Generic;
using System.Linq;

namespace BOTCMod.Experimental
{
    internal class Philosopher : Role
    {
        public Role Ability { get; set; }
        public List<BOTCPlayer> Drunk { get; set; }

        public Philosopher() : base()
        {
            Ability = null;
            Drunk = [];
            MakeButton(text: "Choose Ability", canInteract: true, avoid: p => !p.IsCrewmate);
            Button.ChooseRole = true;
        }

        public override void Die()
        {
            Drunk.ForEach(d => d.Drinks--);
            Drunk = [];
            Ability = null;
        }

        public override void BPress()
        {
            // TODO: comms select role ye
            Ability = Button.role;
            Drunk = PlayerManager.Find(Ability.GetType());
            Button = null;
        }
    }
}
