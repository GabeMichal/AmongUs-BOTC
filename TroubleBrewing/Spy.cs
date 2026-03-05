using AmongUs.GameOptions;
using BOTCMod.CustomOptions;
using BOTCMod.Enums;
using Epic.OnlineServices.Ecom;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BOTCMod.TroubleBrewing
{
    internal class Spy : Role
    {
        public Spy() : base() 
        {
            ImposterText = "See Everyone's Roles And Do Tasks For Once";
            TaskText = "Do tasks to prove your innocence and watch roles to see who is best to kill";
        }

        [HarmonyPatch(typeof(Console), nameof(Console.CanUse))]
        public class SpyDoTasks // Works for evil Spies or Washerwomen
        {
            public static bool Prefix(Console __instance, NetworkedPlayerInfo pc, ref float __result, ref bool canUse, ref bool couldUse)
            {
                var player = pc.Object.Get();
                if (canUse || player == null || player.IsCrewmate || __instance.AllowImpostor || !AllOptions.SpyDoTasks.Get() || !player.HasAbility) return true;
                if (player.Char is Spy or Washerwoman)
                {
                    player.Player.Data.Role.TeamType = RoleTeamTypes.Crewmate;
                    __result = __instance.CanUse(pc, out canUse, out couldUse);
                    player.Player.Data.Role.TeamType = RoleTeamTypes.Impostor;
                    return false;

                    foreach (var task in player.Player.myTasks)
                    {
                        if (!task.IsComplete && task.TaskType != TaskTypes.None && task.FindConsoles().Contains(__instance))
                        {
                            if (Vector2.Distance(__instance.transform.position, player.Player.transform.position) < __instance.UsableDistance)
                            {
                                __result = 0f;
                                couldUse = true;
                            }
                            canUse = true;
                            return false;
                        }
                    }
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CompleteTask))]
        public class NoCountTask
        {
            public static void Postfix(PlayerControl __instance)
            {
                if (__instance.Get()?.Char is Spy && !__instance.Get().IsCrewmate) GameData.Instance.CompletedTasks--;
            }
        }
    }
}
