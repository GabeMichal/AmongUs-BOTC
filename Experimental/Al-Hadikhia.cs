using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOTCMod.Characters
{
    internal class Al_Hadikhia : Role
    {
        public static new RoleButton Button { get; set; }
        public HashSet<byte> KillsFailed { get; set; }
        public Dictionary<byte, bool> CanKill { get; set; }

        public Al_Hadikhia() : base()
        {
            KillsFailed = [];
            CanKill = PlayerControl.AllPlayerControls.ToArray().ToDictionary(p => p.PlayerId, b => true);
            MakeButton(text: "Live", cooldown: 5f);
        }

        public override void BPress()
        {
            foreach (var had in PlayerManager.Find<Al_Hadikhia>())
            {
                had.CanKill[PlayerControl.LocalPlayer.PlayerId] = !had.CanKill[PlayerControl.LocalPlayer.PlayerId];
                if (Button.text == "Live") Button.text = "Die";
                else Button.text = "Live";
            }
            // Utils.Rpc(CustomRPCs.HadikhiaSwap, PlayerControl.LocalPlayer.PlayerId);
        }
    }
}
