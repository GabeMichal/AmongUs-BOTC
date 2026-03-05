using BOTCMod.Enums;
using HarmonyLib;
using UnityEngine;

namespace BOTCMod.TroubleBrewing
{
    internal class Virgin : Role
    {
        public bool used { get; set; }

        public Virgin() : base()
        {
            used = false;
            ImposterText = "Kill A Townsfolk Who Votes For You";
            TaskText = "If the first player to vote for you is a Townsfolk, they will die";
        }

        [HarmonyPatch(typeof(PlayerVoteArea), nameof(PlayerVoteArea.SetVote))]
        public class KillVoter // Does not work, fix
        {
            public static void Postfix(PlayerVoteArea __instance, byte suspectIdx)
            {
                var voter = __instance.TargetPlayerId.Get();
                var voted = suspectIdx.Get();
                if (voted == null || voter == null || voted.IsDrunk() || voted.Player.IsDead()) return;

                //foreach (var virgin in voted.CanDo<Virgin>())
                if (voted.Char is Virgin virgin)
                {
                    if (virgin.used) return;
                    System.Console.WriteLine($"Virgin {suspectIdx} voted by {voter.Player.PlayerId}");
                    virgin.used = true;
                    if (voter.Char.Type == CharTypes.Townsfolk)
                    {
                        HudManager.Instance.Chat.AddChat(PlayerControl.LocalPlayer, voter.Player.Data.PlayerName + " voted for " + virgin.Owner.Player.Data.PlayerName + " and died as a result!", false);
                        __instance.MeetingDie(voted.Player);
                        virgin.Rpc(CustomRPCs.VirginKill, voter);
                    }
                    return;
                }
            }
        }
    }
}
