using HarmonyLib;
using System.Collections.Generic;
using System.Linq;

namespace BOTCMod.Characters
{
    internal class Boomdandy : Role
    {
        public int BoomNum { get; set; }

        public Boomdandy() : base()
        {
            BoomNum = 4; // up to a setting methinks
        }

        [HarmonyPatch(typeof(ExileController), nameof(ExileController.BeginForGameplay))]
        public class BoomGoBoom
        {
            public static void Postfix(ExileController __instance)
            {
                if (!AmongUsClient.Instance.AmHost) return;
                var exiled = __instance.initData.networkedPlayer;
                if (exiled == null) return;
                var player = exiled.Object.Get();
                if (player.CanDo<Boomdandy>().Any())
                {
                    var livingPlayers = PlayerManager.Players.Values.Where(p => !p.Player.Data.IsDead && p != player);
                    HashSet<BOTCPlayer> lastPlayers = [Randy.List(livingPlayers.Where(p => !p.IsCrewmate))];
                    while (lastPlayers.Count < 4) // TODO: change to a setting
                    {
                        var options = livingPlayers.Where(p => !lastPlayers.Contains(p) && p.IsCrewmate);
                        if (!options.Any()) break;
                        lastPlayers.Add(Randy.List(options));
                    }
                    foreach (var p in livingPlayers.Except(lastPlayers))
                    {
                        p.Player.Die(DeathReason.Kill, false);
                    }
                }
            }
        }
    }
}
