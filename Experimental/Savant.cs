using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BOTCMod.Characters
{
    internal class Savant : Role
    {
        public static Dictionary<byte, DateTime> BodyTimes { get; set; }

        public Savant() : base()
        {
        }

        [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.ReportDeadBody))]
        public class LearnTime
        {
            public static void Postfix(PlayerControl __instance, NetworkedPlayerInfo target)
            {
                if (__instance.CanDo<Savant>().Any() && !__instance.IsDrunk())
                {
                    if (!BodyTimes.TryGetValue(target.PlayerId, out DateTime time)) return;
                    var span = DateTime.UtcNow - time;
                    HudManager.Instance.Chat.AddChat(__instance, $"This body has been dead for {span.TotalSeconds} seconds.");
                }
            }
        }
    }
}
