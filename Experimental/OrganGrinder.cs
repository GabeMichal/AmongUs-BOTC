using HarmonyLib;
using System.Collections.Generic;
using System.Linq;

namespace BOTCMod.Characters
{
    internal class OrganGrinder : Role
    {
        public static Dictionary<byte, int> Votes { get; set; }
        public static Dictionary<byte, bool> Voted { get; set; }
        public bool Active { get; set; }

        public OrganGrinder() : base()
        {
            Active = false;
            MakeButton(text: "Activate");
        }

        public override void BPress()
        {
            Active = !Active;
            if (Active) Button.text = "Deactivate";
            else Button.text = "Activate";
        }

        [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.PopulateResults))]
        public class HideResults
        {
            public static void Postfix(MeetingHud __instance)
            {
                if (!AmongUsClient.Instance.AmHost) return;
                if (PlayerManager.Find<OrganGrinder>().Where(o => o.Active && !o.IsDrunk() && o.Owner.HasAbility).Any())
                {
                    foreach (var og in PlayerManager.Find<OrganGrinder>()) og.Active = false;
                    var maxVotes = Votes.Values.Max();
                    Dictionary<byte, List<byte>> tied = [];
                    foreach (var voter in __instance.playerStates)
                    {
                        if (!Voted[voter.TargetPlayerId]) continue;
                        if (Votes[voter.VotedFor] == maxVotes)
                        {
                            if (!tied.ContainsKey(voter.VotedFor)) tied[voter.VotedFor] = [];
                            tied[voter.VotedFor].Add(voter.TargetPlayerId);
                        }
                    }
                    foreach (var kvp in tied)
                    {
                        var voter = Randy.List(kvp.Value);
                        voter.GetVoter().SetVote(kvp.Key);
                    }
                    // TODO: Utils.Rpc(CustomRPCs.OrganGrinderReset, tied);
                }
            }
        }

        [HarmonyPatch(typeof(PlayerVoteArea), nameof(PlayerVoteArea.SetVote))]
        public class HideVote
        {
            public static bool Prefix(PlayerVoteArea __instance, byte suspectIdx)
            {
                if (PlayerManager.Find<OrganGrinder>().Where(o => o.Active && !o.IsDrunk() && o.Owner.HasAbility).Any())
                {
                    Votes[suspectIdx]++;
                    Voted[__instance.TargetPlayerId] = true;
                    // TODO: Utils.Rpc(CustomRPCs.OrganGrinderVote, __instance.TargetPlayerId, suspectIdx);
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Close))]
        public class Reset
        {
            public static void Postfix()
            {
                foreach (var player in PlayerControl.AllPlayerControls)
                {
                    Votes[player.PlayerId] = 0;
                    Voted[player.PlayerId] = false;
                }
            }
        }
    }
}
