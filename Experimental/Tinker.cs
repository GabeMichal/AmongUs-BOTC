using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using Reactor.Utilities.Extensions;

namespace BOTCMod.Characters
{
    internal class Tinker : Role
    {
        public Tinker() : base()
        {

        }

        [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CompleteTask))]
        public static class TinkerDie
        {
            public static void Postfix(PlayerControl __instance)
            {
                if (__instance == PlayerControl.LocalPlayer && __instance.CanDo<Tinker>().Any())
                {
                    if (Randy.Rand.Next(5) == 0)
                    {
                        if (__instance.Get().CanKill(__instance.Get()))
                        {
                            __instance.RpcMurderPlayer(__instance, true);
                        }
                    }
                }
            }
        }
    }
}
