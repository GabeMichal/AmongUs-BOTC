using HarmonyLib;
using System;
using UnityEngine;

namespace BOTCMod.Characters
{
    internal class Fearmonger : Role
    {
        public DateTime TimeUsed { get; set; }
        public BOTCPlayer Target { get; set; }

        public Fearmonger() : base() 
        {
            TimeUsed = DateTime.MinValue;
            Target = null;
            MakeButton(text: "Fear", canInteract: true, cooldown: 20f, avoid: p => p == Target, skip: p => !p.IsCrewmate);
        }

        public override void AbilityHUD(HudManager __instance)
        {
            if (Button != null && !Owner.IsCrewmate && Button.skip == null) Button.skip = p => !p.IsCrewmate;
            if (Button != null && Owner.IsCrewmate && Button.skip != null) Button.skip = null;
        }

        public override void BPress()
        {
            Target = Button.target;
            // Utils.Rpc(CustomRPCs.Fearmonger, Owner.Player.PlayerId, Target);
        }

        [HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.CalculateLightRadius))]
        public static class Flicker
        {
            public static void Postfix(ShipStatus __instance, NetworkedPlayerInfo player, ref float __result)
            {
                var mult = 1f;
                foreach (var monger in PlayerManager.Find<Fearmonger>())
                {
                    var thisMult = Mathf.Lerp(1f, 0f, Mathf.Abs(1 - (float)(monger.TimeUsed - DateTime.UtcNow).TotalSeconds)); // Lasts 2 seconds
                    if (mult > thisMult) mult = thisMult;
                }
                __result *= mult;
            }
        }

        [HarmonyPatch(typeof(ExileController), nameof(ExileController.BeginForGameplay))]
        public static class FearLoss
        {
            public static void Postfix(ExileController __instance)
            {
                if (!AmongUsClient.Instance.AmHost) return;
                var exiled = __instance.initData.networkedPlayer?.Object;
                if (exiled == null) return;
                foreach (var monger in PlayerManager.Find<Fearmonger>())
                {
                    if (monger.Target.Player == exiled)
                    {
                        Utils.EndGame(!monger.Target.IsCrewmate, true);
                        break;
                    }
                }
            }
        }
    }
}
