using HarmonyLib;
using System.Linq;

namespace BOTCMod.Characters
{
    internal class EvilTwin : Role
    {
        public byte Twin { get; set; }

        public EvilTwin() : base()
        {
            Twin = byte.MaxValue;
            if (PlayerManager.Players.Count == PlayerControl.AllPlayerControls.Count) Load();
        }

        public void Load()
        {
            Twin = Randy.List(PlayerManager.Players.Values.Where(p => p.IsCrewmate != Owner.IsCrewmate)).Player.PlayerId;
        }

        [HarmonyPatch(typeof(ExileController), nameof(ExileController.BeginForGameplay))]
        public class TwinVotedLoss
        {
            public static void Postfix(ExileController __instance)
            {
                if (!AmongUsClient.Instance.AmHost) return;
                var exiled = __instance.initData.networkedPlayer;
                if (exiled == null || !exiled.Object.Get().IsCrewmate) return;
                foreach (var evilTwin in PlayerManager.Find<EvilTwin>())
                {
                    if (evilTwin.IsDrunk() || !evilTwin.Owner.HasAbility) continue;
                    if (exiled.Object == evilTwin.Owner.Player || exiled.PlayerId == evilTwin.Twin)
                    {
                        Utils.EndGame(false, true);
                    }
                }
            }
        }
    }
}
