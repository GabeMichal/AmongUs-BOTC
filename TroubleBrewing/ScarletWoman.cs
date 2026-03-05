using AmongUs.GameOptions;
using BOTCMod.CustomOptions;
using BOTCMod.Enums;
using HarmonyLib;
using System.Linq;

namespace BOTCMod.TroubleBrewing
{
    internal class ScarletWoman : Role
    {
        public bool used;
        public ScarletWoman() : base()
        {
            used = false;
            ImposterText = "Transfer Your Power Into A Crewmate";
            TaskText = "If you lose prematurely, a new imposter will be born";
        }

        [HarmonyPatch(typeof(ExileController), nameof(ExileController.BeginForGameplay))]
        public class ScarletWomanTakeover
        {
            public static void Postfix(ExileController __instance)
            {
                if (!AmongUsClient.Instance.AmHost) return;
                var exiled = __instance.initData.networkedPlayer?.Object?.Get();
                if (exiled == null || exiled.IsCrewmate) return;

                var livingPlayers = PlayerManager.Players.Values.Where(p => !p.Player.Data.IsDead && p != exiled);
                var livingImps = livingPlayers.Where(p => !p.IsCrewmate).ToList();
                if (livingImps.Count == 0 && livingPlayers.Count() >= AllOptions.WomanTransferMax.Get())
                {
                    foreach (var player in PlayerManager.Players.Values)
                    {
                        //foreach (var wamen in player.CanDo<ScarletWoman>())
                        if (player.Char is ScarletWoman wamen)
                        {
                            if (wamen == null || player.IsDrunk() || wamen.used) continue;

                            System.Console.WriteLine("Starting Scarlet Woman Takeover");
                            var newImp = Randy.List(livingPlayers);
                            newImp.ChangeTeam();
                            newImp.ChangeChar(typeof(Imposter));
                            wamen.used = true;
                            exiled.Player.Die(DeathReason.Kill, false);
                            System.Console.WriteLine("Scarlet Woman Transfer Facilitated, Sending RPC");
                            wamen.Rpc(CustomRPCs.ScarletUsed);
                            return;
                        }
                    }
                }
            }
        }
    }
}
