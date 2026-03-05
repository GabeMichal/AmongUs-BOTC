using AmongUs.GameOptions;
using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BOTCMod.Characters
{
    internal class Mutant : Role
    {
        public Madness MadRule { get; set; }

        public Mutant() : base()
        {
            MadRule = null;
        }

        [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Close))]
        public class ChooseMadness
        {
            public static void Postfix()
            {
                Madness.ActiveRules = [];
                foreach (var mutant in PlayerControl.LocalPlayer.CanDo<Mutant>())
                {
                    var rule = Randy.Rand.Next(Madness.Rules.Count);
                    object parameter = rule switch
                    {
                        1 => Randy.List(ShipStatus.Instance.AllRooms.ToArray()),
                        7 => Randy.List(PlayerManager.Players.Values.Where(p => !p.Player.Data.IsDead)),
                        _ => 0,
                    };
                    float limit = rule switch
                    {
                        0 => Randy.Rand.Next(PlayerControl.LocalPlayer.Data.Tasks.ToArray().Where(t => !t.Complete).Count() + 1),
                        6 or 11 => Randy.Rand.Next(5),
                        9 => 5*Randy.Rand.Next(2, 13),
                        _ => 0,
                    };
                    mutant.MadRule = new Madness(rule, parameter, limit);
                    Madness.ActiveRules.Add(mutant.MadRule);
                }
                foreach (var cerenovus in PlayerManager.Find<Cerenovus>().Where(c => c.Target == PlayerControl.LocalPlayer.PlayerId))
                {
                    Madness.ActiveRules.Add(cerenovus.MadRule);
                }
            }
        }

        [HarmonyPatch(typeof(UseButton), nameof(UseButton.DoClick))]
        public class TerminalMadness
        {
            public static void Postfix(UseButton __instance)
            {
                if (__instance.currentTarget == null) return;
                foreach (var rule in Madness.ActiveRules)
                {
                    if (rule.Index == 4 && Madness.Terminals.Contains(__instance.currentTarget.UseIcon)) rule.Value += 1; // Using a terminal (admin, cams, etc)
                }
            }
        }

        [HarmonyPatch(typeof(AbilityButton), nameof(AbilityButton.DoClick))]
        public class AbilityMadness
        {
            public static void Postfix(AbilityButton __instance)
            {
                foreach (var rule in Madness.ActiveRules)
                {
                    if (rule.Index == 5 || rule.Index == 6) rule.Value += 1; // Using an ability
                }
            }
        }

        [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CmdReportDeadBody))]
        public class ReportMadness
        {
            public static void Postfix(PlayerControl __instance)
            {
                if (__instance != PlayerControl.LocalPlayer) return;
                foreach (var rule in Madness.ActiveRules)
                {
                    if (rule.Index == 12) rule.Value += 1; // Body reported
                }
            }
        }

        [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcCompleteTask))]
        public class TaskMadness
        {
            public static void Postfix(PlayerControl __instance)
            {
                if (__instance != PlayerControl.LocalPlayer) return;
                foreach (var rule in Madness.ActiveRules)
                {
                    if (rule.Index == 0 || rule.Index == 3) rule.Value += 1; // Tasks completed or not completed
                }
            }
        }

        public static void TimedMadness(PlayerControl __instance)
        {
            foreach (var rule in Madness.ActiveRules)
            {
                List<int> timeRules = [1, 2, 7, 8, 9];
                if (!timeRules.Contains(rule.Index)) continue;
                rule.Limit += Time.deltaTime;
                bool passed = false;
                switch (rule.Index)
                {
                    case 1: // In a certain room
                        if (((PlainShipRoom)rule.Parameter).roomArea.OverlapPoint(__instance.GetTruePosition()))
                        {
                            passed = true;
                            break;
                        }
                        break;
                    case 2: // Not seen by people
                        passed = true;
                        foreach (var player in PlayerManager.Players.Values.Where(p => p.Player != __instance && !p.Player.Data.IsDead))
                        {
                            if (Vector3.Distance(__instance.GetTruePosition(), player.Player.GetTruePosition()) <
                                GameOptionsManager.Instance.currentNormalGameOptions.GetFloat(FloatOptionNames.CrewLightMod))
                            {
                                passed = false;
                                break;
                            }
                        }
                        break;
                    case 7: // Near a certain player
                        var target = (PlayerControl)rule.Parameter;
                        if (target != null && Vector3.Distance(__instance.GetTruePosition(), target.GetTruePosition()) < 2f)
                            passed = true;
                        break;
                    case 8: // Always moving
                        if (Vector2.Distance(__instance.GetTruePosition(), (Vector2)rule.Parameter) > 0.05f) passed = false;
                        else passed = true;
                        rule.Parameter = __instance.GetTruePosition();
                        break;
                    case 9: // On a vent
                        rule.Limit -= Time.deltaTime; // Limit is a parameter, not based on round length
                        foreach (var vent in ShipStatus.Instance.AllVents)
                        {
                            if (Vector3.Distance(__instance.GetTruePosition(), vent.transform.position) < 1f)
                            {
                                rule.Value += Time.deltaTime;
                                break;
                            }
                        }
                        break;
                }
                if (passed) rule.Value += Time.deltaTime * 2;
            }
        }

        [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
        public class TimingMadness
        {
            public static void Postfix()
            {
                TimedMadness(PlayerControl.LocalPlayer);
            }
        }
    }
}
