using HarmonyLib;
using System;
using System.Collections.Generic;

namespace BOTCMod.Characters
{
    internal class Cannibal : Role
    {
        public Role LastExiled { get; set; }
        public bool poisoned { get; set; }

        public Cannibal() : base()
        {
            LastExiled = null;
            poisoned = false;
            ImposterText = "Devour The Exiled";
            TaskText = "Vote out good players to use their ability";
        }

        [HarmonyPatch(typeof(ExileController), nameof(ExileController.WrapUp))]
        public static class EatPlayer
        {
            public static void Postfix(ExileController __instance)
            {
                var exiled = __instance.initData.networkedPlayer?.Object?.Get();
                if (exiled == null) return;
                foreach (var cannibal in PlayerManager.Find<Cannibal>())
                {
                    Type newChar;
                    if (!exiled.IsCrewmate)
                    {
                        newChar = exiled.bluff ?? exiled.GetFalseRole(true);
                        cannibal.poisoned = true;
                    }
                    else
                    {
                        newChar = exiled.Char.GetType();
                        cannibal.poisoned = false;
                    }
                    cannibal.LastExiled = newChar.ToRole(cannibal.Owner);
                    cannibal.LastExiled.Button?.sprite = null;
                }
            }
        }

        public override void AbilityHUD(HudManager __instance)
        {
            List<string> goodNames = ["Active", "Ability?", "Interact?"];
            if (LastExiled != null && LastExiled.Button != null && !goodNames.Contains(LastExiled.Button.text))
            {
                LastExiled.Button.text = "Ability?";
                if (LastExiled.Button.canInteract) LastExiled.Button.text = "Interact?";
            }
        }
    }
}
