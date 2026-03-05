using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BOTCMod.Characters
{
    internal class TeaLady : Role
    {
        public List<byte> Highlighted { get; set; }

        public TeaLady() : base()
        {
            ImposterText = "Protect Your Friends Passively";
            TaskText = "If the two players closest to you are good, they cannot die";
            Highlighted = [];
        }

        public override void AbilityHUD(HudManager __instance)
        {
            var myPosition = Owner.Player.GetTruePosition();
            var highlighted = PlayerManager.Players.Values.OrderBy(p => Vector2.Distance(myPosition, p.Player.GetTruePosition())).ToList();
            Highlighted = [highlighted[0].Player.PlayerId, highlighted[1].Player.PlayerId];
        }
    }
}
