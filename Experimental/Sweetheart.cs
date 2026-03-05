using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOTCMod.Characters
{
    internal class Sweetheart : Role
    {
        public BOTCPlayer Drunk { get; set; }

        public Sweetheart() : base()
        {
            Drunk = null;
        }

        public override void Die()
        {
            Drunk = Randy.List(PlayerManager.Players.Values.Where(p => !p.IsDead && p.IsCrewmate));
            Drunk.Drinks++;
        }

        public override void AbilityHUD(HudManager __instance)
        {
            if (Drunk != null)
            {
                Drunk.Drinks--;
                Drunk = null;
            }
        }
    }
}
