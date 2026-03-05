using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using System.Linq;

namespace BOTCMod.Characters
{
    internal class PoppyGrower : Role
    {
        public static bool SeenTeam { get; set; }

        public PoppyGrower() : base()
        {
            SeenTeam = false;
        }

        [HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.BeginImpostor))]
        public static class HideTeam
        {
            public static bool Prefix(IntroCutscene __instance, List<PlayerControl> yourTeam)
            {
                if (PlayerManager.Find<PoppyGrower>().Any() && !SeenTeam)
                {
                    SeenTeam = true;
                    List<PlayerControl> solo = new();
                    solo.Add(PlayerControl.LocalPlayer);
                    __instance.BeginImpostor(solo);
                    return false;
                }
                return true;
            }
        }
    }
}
