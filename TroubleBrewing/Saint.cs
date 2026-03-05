using BOTCMod.Enums;
using HarmonyLib;
using Reactor.Utilities;
using System.Linq;

namespace BOTCMod.TroubleBrewing
{
    internal class Saint : Role
    {
        public Saint() : base() 
        {
            ImposterText = "Avoid Being Exiled At All Costs";
            TaskText = "If you are exiled, you will lose";
        }

        [HarmonyPatch(typeof(ExileController), nameof(ExileController.BeginForGameplay))]
        public class Lose
        {
            public static void Postfix(ExileController __instance, bool voteTie)
            {
                var exiled = __instance.initData.networkedPlayer;
                if (exiled == null) return;
                var player = exiled.Object.Get();
                if (player != null && player.Char is Saint && !player.IsDrunk())
                {
                    Coroutines.Start(Utils.EndGame(!player.IsCrewmate, true));
                    player.Char.Rpc(CustomRPCs.EndGame, !player.IsCrewmate);
                }
            }
        }
    }
}
