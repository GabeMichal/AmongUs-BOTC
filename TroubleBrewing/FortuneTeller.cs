using BOTCMod.CustomOptions;
using HarmonyLib;
using System.Collections.Generic;
using System.Linq;

namespace BOTCMod.TroubleBrewing
{
    internal class FortuneTeller : Role
    {
        public byte redHerring { get; set; }

        public FortuneTeller() : base()
        {
            redHerring = Randy.List(PlayerControl.AllPlayerControls.ToArray()).PlayerId;
            ImposterText = "Find The Closest Players To A Kill";
            TaskText = "Report a body to find the two closest players to the kill";
        }

        [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CmdReportDeadBody))]
        public class CheckFortune
        {
            public static void Postfix(PlayerControl __instance, NetworkedPlayerInfo target)
            {
                if (target == null) return; // doesn't activate on button press
                var fortuneTeller = __instance.Think<FortuneTeller>();
                if (!fortuneTeller.Any() || !__instance.Get().HasAbility) return;

                System.Console.WriteLine($"Fortune Teller {__instance.PlayerId} reporting body {target.PlayerId}");
                if (target.Object.Get() == null)
                {
                    HudManager.Instance.Chat.AddChat(PlayerControl.LocalPlayer, "No data was able to be gathered from this corpse.", false);
                    return;
                }

                var bodyInfo = fortuneTeller[0].GetInfo(target.Object.Get()) as List<byte>;
                if (target.Object.Get().ClosestPlayers.Count+bodyInfo.Count < 4)
                {
                    HudManager.Instance.Chat.AddChat(PlayerControl.LocalPlayer, $"You can tell that {target.PlayerName} was a {target.Object.Get().Char.Name}", false);
                    return;
                }

                if (Randy.Rand.Next(2) == 1) (bodyInfo[1], bodyInfo[0]) = (bodyInfo[0], bodyInfo[1]);
                HudManager.Instance.Chat.AddChat(PlayerControl.LocalPlayer, "The two closest players to the kill were " + bodyInfo[0].GetPlayer().PlayerName + " and " + bodyInfo[1].GetPlayer().PlayerName, false);
            }
        }

        public override object GetTrueInfo(object param = null)
        {
            List<byte> players = ((BOTCPlayer)param).ClosestPlayers;
            if (players.Count < 2) return players;
            if (Randy.Rand.Next(100) < AllOptions.FortuneMissChance.Get() && !redHerring.Get().Player.Data.IsDead) players[0] = redHerring;
            return players;
        }

        public override object GetFalseInfo(object param = null)
        {
            var owner = (BOTCPlayer)param;
            var possiblePlayers = PlayerManager.Players.Values.Where(p => !p.Player.Data.IsDead && !owner.ClosestPlayers.Contains(p.Player.PlayerId) && p.Player.PlayerId != redHerring).ToList();
            List<byte> falseInfo = [Randy.List(possiblePlayers).Player.PlayerId];
            possiblePlayers.Remove(falseInfo.First().Get());
            falseInfo.Add(Randy.List(possiblePlayers).Player.PlayerId);
            return falseInfo;
        }
    }
}
