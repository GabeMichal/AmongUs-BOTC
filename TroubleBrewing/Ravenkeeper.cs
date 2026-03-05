using System;
using HarmonyLib;
using BOTCMod.Enums;
using BOTCMod.CustomOptions;
using UnityEngine;
using System.Linq;

namespace BOTCMod.TroubleBrewing
{
    internal class Ravenkeeper : Role
    {
        public byte Murderer { get; set; } // Isn't working (Role kill logic), fix
        public float Timer { get; set; }

        public Ravenkeeper() : base()
        {
            Murderer = byte.MaxValue;
            Timer = AllOptions.RavenActive.Get();
            ImposterText = "Swarm Your Killer With Ravens";
            TaskText = "After you are killed, ravens will reveal that player";
        }

        // To do: animation for ravens
        [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.FixedUpdate))]
        public class NameChange
        {
            public static void Postfix(PlayerControl __instance)
            {
                if (PlayerManager.Find<Ravenkeeper>().Where(p => p.Murderer == __instance.PlayerId).Any())
                {
                    // TODO: Play Animation
                }
            }
        }
    }
}
