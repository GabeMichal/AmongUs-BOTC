using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BOTCMod.Characters
{
    internal class Magician : Role
    {
        public static bool SeenTeam { get; set; }

        public Magician()
        {
            SeenTeam = false;
        }

        [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
        public class SetTarget
        {
            public static bool Prefix(HudManager __instance)
            {
                if (!__instance.KillButton.isActiveAndEnabled) return true;
                if (PlayerManager.Players.Values.Select(p => p.Think<Magician>().Any()).Where(m => m).Any() || PlayerManager.Find<PoppyGrower>().Any())
                {
                    if (!PlayerControl.LocalPlayer.moveable) return true;
                    var num = float.MaxValue;
                    PlayerControl result = null;
                    foreach (var player in PlayerManager.Players.Values)
                    {
                        if (player.IsDead || player.Player.inVent || player.Player == PlayerControl.LocalPlayer || !player.Player.Collider.enabled) continue;
                        if (Vector2.Distance(PlayerControl.LocalPlayer.GetTruePosition(), player.Player.GetTruePosition()) > num) continue;
                        var vector = PlayerControl.LocalPlayer.GetTruePosition() - player.Player.GetTruePosition();
                        if (PhysicsHelpers.AnyNonTriggersBetween(PlayerControl.LocalPlayer.GetTruePosition(),
                            vector.normalized, vector.magnitude, Constants.ShipAndObjectsMask)) continue;
                        num = Vector2.Distance(PlayerControl.LocalPlayer.GetTruePosition(), player.Player.GetTruePosition());
                        result = player.Player;
                    }
                    if (result != null)
                    {
                        if (num > KillDistance) return true;
                        __instance.KillButton.SetTarget(result);
                        return false;
                    }
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.BeginImpostor))]
        public static class MagicianOnTeam
        {
            public static bool Prefix(IntroCutscene __instance, List<PlayerControl> yourTeam)
            {
                if (!SeenTeam && PlayerManager.Find<Magician>().Any())
                {
                    SeenTeam = true;
                    List<PlayerControl> newTeam = new();
                    foreach (var magician in PlayerManager.Find<Magician>())
                    {
                        newTeam.Add(magician.Owner.Player);
                    }
                    __instance.BeginImpostor(newTeam);
                    return false;
                }
                return true;
            }
        }
    }
}
