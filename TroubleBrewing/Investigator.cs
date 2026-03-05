using BOTCMod.CustomOptions;
using BOTCMod.Enums;
using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BOTCMod.TroubleBrewing
{
    internal class Investigator : Role
    {
        public Dictionary<int, bool> VentsUsed { get; set; }

        public Investigator() : base() 
        {
            ImposterText = "Catch Imposters Venting";
            TaskText = "Vents will light up when imposters are found in them";
            VentsUsed = [];
        }

        [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.FixedUpdate))]
        public class HighlightVent
        {
            public static void Postfix(PlayerControl __instance)
            {
                foreach (var investigator in PlayerControl.LocalPlayer.Think<Investigator>())
                {
                    if (PlayerControl.LocalPlayer.IsDead()) return;
                    foreach (var vent in ShipStatus.Instance.AllVents)
                    {
                        if (vent == null || vent.myRend == null) continue;

                        if (__instance == PlayerControl.LocalPlayer)
                        {
                            if (!investigator.VentsUsed.ContainsKey(vent.Id)) investigator.VentsUsed[vent.Id] = false;
                            if (investigator.VentsUsed[vent.Id]) vent.myRend.color = RoleStuff.ColorTypes[CharTypes.Demon];
                            else vent.myRend.color = Color.white;
                            investigator.VentsUsed[vent.Id] = false;
                        }
                        if (__instance.inVent && Vector2.Distance(__instance.GetTruePosition(), vent.transform.position) < 1f)
                        {
                            int v = (int)investigator.GetInfo(vent.Id);
                            investigator.VentsUsed[v] = true;
                        }
                    }
                    Dictionary<int, int> ventMap = [];
                    for (int i = 0; i < ShipStatus.Instance.AllVents.Count; i++) ventMap[i] = ShipStatus.Instance.AllVents[i].Id;
                    System.Console.WriteLine(ventMap.ToString());
                }
            }
        }

        public override object GetTrueInfo(object param = null)
        {
            return ShipStatus.Instance.AllVents[(int)param].Id;
        }

        public override object GetDrunkInfo(object param = null)
        {
            var thisId = GetTrueInfo(param);
            if ((int)thisId % 2 == 0) return thisId;
            return GetFalseInfo(param);
        }

        public override object GetFalseInfo(object param = null)
        {
            var vent = ShipStatus.Instance.AllVents[(int)param];
            Vent[] vents = [vent.Right, vent.Left, vent.Center];
            vents = [.. vents.Where(v => v != null && v.Id != vent.Id)];
            var notUsed = vents.Where(v => VentsUsed[v.Id]);
            return notUsed.Any() ? Randy.List(notUsed).Id : Randy.List(vents).Id; // TODO: test test test ! very hard
        }
    }
}
