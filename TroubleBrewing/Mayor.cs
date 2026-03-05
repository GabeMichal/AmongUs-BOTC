using BOTCMod.CustomOptions;
using BOTCMod.Enums;
using HarmonyLib;
using Reactor.Utilities;
using System.Linq;

namespace BOTCMod.TroubleBrewing
{
    internal class Mayor : Role
    {
        public Mayor() : base() 
        {
            ImposterText = "Vote however you want";
            TaskText = "Vote on 4, 7, etc safely!";
        }

        /*[HarmonyPatch(typeof(ExileController), nameof(ExileController.BeginForGameplay))]
        public class MayorWin
        {
            public static void Postfix(ExileController __instance, bool voteTie)
            {
                var mayor = PlayerControl.LocalPlayer.CanDo<Mayor>();
                if (!mayor.Any()) return;

                var exiled = __instance.initData.networkedPlayer;
                var player = mayor.First().Owner;
                if (player.IsDead() || player.IsDrunk()) return;

                var livingPlayers = PlayerManager.Players.Values.Where(p => !p.Player.Data.IsDead && p.Player != exiled?.Object).ToList();
                var livingImps = livingPlayers.Where(p => !p.Alignment).ToList();
                var mayorWins = (exiled == null && ((!voteTie && AllOptions.MayorWinsOnSkip.Get()) || (voteTie && AllOptions.MayorWinsOnTie.Get())))
                    || (AllOptions.MayorWinsOnVote.Get() && exiled?.Role?.TeamType == RoleTeamTypes.Crewmate);
                if (mayorWins && livingImps.Count * 3 >= livingPlayers.Count && (exiled == null || livingImps.Count == livingPlayers.Count))
                {
                    Coroutines.Start(Utils.EndGame(player.Alignment, true));
                    mayor.First().Rpc(CustomRPCs.EndGame, player.Alignment);
                    return;
                }
            }
        }

        [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Close))]
        public class MayorStall
        {
            public static void Postfix(MeetingHud __instance)
            {
                if (PlayerManager.Find<Mayor>().Where(m => !m.IsDrunk() && !m.Owner.IsDead()).Any())
                {
                    var livingPlayers = PlayerManager.Players.Values.Where(p => !p.Player.Data.IsDead).ToList();
                    var livingImps = livingPlayers.Where(p => p.IsImposter).ToList();
                    if (livingImps.Count * 3 >= livingPlayers.Count)
                        ShipStatus.Instance.Systems[SystemTypes.Sabotage].Cast<SabotageSystemType>().SetInitialSabotageCooldown();
                }
            }
        }*/

        [HarmonyPatch(typeof(EmergencyMinigame), nameof(EmergencyMinigame.Update))]
        public class MayorButton
        {
            public static void Postfix(EmergencyMinigame __instance)
            {
                //if (PlayerControl.LocalPlayer.CanDo<Mayor>().Any())
                if (PlayerControl.LocalPlayer.Get()?.Char is Mayor)
                {
                    System.Console.WriteLine(__instance.state);
                    int sabState = 3;
                    if (sabState == __instance.state && !__instance.ButtonActive) __instance.ButtonActive = true;
                }
            }
        }
    }
}
