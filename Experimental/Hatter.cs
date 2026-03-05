using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOTCMod.Characters
{
    internal class Hatter : Role
    {
        public static RoleButton Button { get; set; }

        public Hatter() : base()
        {
            if (Button == null) MakeButton(uses: 0, text: "Tea Party!");
        }

        public override void BPress()
        {
            // pick a new evil character to be?
            Button.uses--;
        }
    }
}
