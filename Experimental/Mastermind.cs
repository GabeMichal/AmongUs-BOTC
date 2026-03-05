using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;

namespace BOTCMod.Characters
{
    internal class Mastermind : Role
    {
        public bool GameGoing { get; set; }

        public Mastermind() : base()
        {
            GameGoing = false;
        }

        [HarmonyPatch(typeof(GameManager), nameof(GameManager.RpcEndGame))]
        public static class EndGamePatch
        {
            public static bool Prefix(GameOverReason endReason, bool showAd)
            {
                foreach (var mastermind in PlayerManager.Find<Mastermind>())
                {
                    if (mastermind.GameGoing) continue;
                    if (endReason == GameOverReason.CrewmatesByVote || endReason == GameOverReason.CrewmateDisconnect)
                    {
                        mastermind.GameGoing = true;
                        return false;
                    }
                }
                return true;
            }
        }

        public override void MeetingEnd()
        {
            foreach (var mastermind in PlayerManager.Find<Mastermind>())
            {
                mastermind.GameGoing = false;
            }
        }
    }
}
