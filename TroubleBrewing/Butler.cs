using BOTCMod.Enums;
using HarmonyLib;
using System.Collections.Generic;
using System.Linq;

namespace BOTCMod.TroubleBrewing
{
    internal class Butler : Role
    {
        public byte TrueMaster { get; set; }
        public byte Master { get; set; }

        public Butler() : base()
        {
            TrueMaster = byte.MaxValue;
            Master = byte.MaxValue;
            ImposterText = "Vote With Your Master";
            TaskText = "Choose a master to serve and vote with";
            MakeButton(text: "Serve", canInteract: true, cooldown: 5f, avoid: p => p.Player.PlayerId == Master);
        }

        public void SetMaster(byte master)
        {
            TrueMaster = master;
            this.Rpc(CustomRPCs.ButlerMaster, master);
        }

        public override void MeetingStart()
        {
            if (TrueMaster == byte.MaxValue || TrueMaster.GetPlayer().IsDead)
            {
                var possibleMasters = PlayerManager.Players.Values.Where(p => p.Player != PlayerControl.LocalPlayer && !p.Player.Data.IsDead);
                if (Master == byte.MaxValue || Master.GetPlayer().IsDead)
                {
                    Master = Randy.List(possibleMasters).Player.PlayerId;
                    if (!IsDrunk()) SetMaster(Master);
                }
                else if (!IsDrunk()) SetMaster(Randy.List(possibleMasters).Player.PlayerId);
            }
            else if (Master == byte.MaxValue || Master.GetPlayer().IsDead)
            {
                Master = TrueMaster;
            }
            HudManager.Instance.Chat.AddChat(PlayerControl.LocalPlayer, "You are now the Butler of " + Master.GetPlayer().PlayerName, false);
            HudManager.Instance.Chat.AddChat(PlayerControl.LocalPlayer, "Your vote will be redirected to theirs.", false);
        }

        public override void MeetingEnd()
        {
            SetMaster(byte.MaxValue);
            Master = byte.MaxValue;
        }

        [HarmonyPatch(typeof(PlayerVoteArea), nameof(PlayerVoteArea.SetVote))] // Doesn't work, fix
        public class ButlerVote
        {
            public static bool Prefix(PlayerVoteArea __instance, byte suspectIdx)
            {
                System.Console.WriteLine($"Player Vote: {__instance.TargetPlayerId} to {suspectIdx}");
                //foreach (var butler in __instance.TargetPlayerId.Get()?.CanDo<Butler>())
                if (__instance.TargetPlayerId.Get()?.Char is Butler butler)
                {
                    System.Console.WriteLine($"Butler Vote Registered");
                    if (butler.TrueMaster != byte.MaxValue && !butler.IsDrunk())
                    {
                        var master = butler.TrueMaster.GetVoter();
                        if (master.DidVote)
                        {
                            if (master.VotedFor == suspectIdx || master.VotedFor == PlayerVoteArea.MissedVote || master.VotedFor == PlayerVoteArea.DeadVote || master.VotedFor == PlayerVoteArea.SkippedVote) return true;
                            __instance.SetVote(master.VotedFor);
                            return false;
                        }
                    }
                }
                return true;
            }
        }

        public override void BPress()
        {
            Master = Button.target.Player.PlayerId;
            if (!IsDrunk()) SetMaster(Button.target.Player.PlayerId);
        }
    }
}
