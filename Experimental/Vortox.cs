using System.Linq;
using HarmonyLib;
using Reactor.Utilities;

namespace BOTCMod.Characters
{
    internal class Vortox : Role
    {
        public Vortox() : base()
        {
            ImposterText = "Black is White. Right is Wrong. Left is Right. Up is Long.";
            TaskText = "If skipping is unanimous, evil wins. Townsfolk abilities yield false info.";
        }

        [HarmonyPatch(typeof(ExileController), nameof(ExileController.BeginForGameplay))]
        public class VortoxSkip
        {
            public static void Postfix(ExileController __instance)
            {
                if (!AmongUsClient.Instance.AmHost) return;
                if (PlayerManager.Find<Vortox>().Any())
                {
                    foreach (var p in MeetingHud.Instance.playerStates)
                    {
                        if (p.DidVote && p.VotedFor != PlayerVoteArea.SkippedVote) return;
                    }
                    Coroutines.Start(Utils.EndGame(false, true));
                }
            }
        }
    }
}
