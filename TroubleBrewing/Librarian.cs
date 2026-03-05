using BOTCMod.CustomOptions;
using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BOTCMod.TroubleBrewing
{
    internal class Librarian : Role
    {
        public bool AdminActive { get; set; }
        public List<int> DrunkDiffs { get; set; }

        public Librarian() : base()
        {
            AdminActive = false;
            DrunkDiffs = [];
            ImposterText = "Track The Crew's Movements";
            TaskText = "View the Admin table at any time. Finish tasks to refill your timer";
            List<ImageNames> adminSp = [ImageNames.AdminMapButton, ImageNames.AirshipAdminButton, ImageNames.MIRAAdminButton, ImageNames.PolusAdminButton];
            Sprite sprite = null;
            if (ShipStatus.Instance != null && ShipStatus.Instance.AllConsoles.Any())
            {
                var console = ShipStatus.Instance.AllConsoles.FirstOrDefault(c => adminSp.Contains(c.UseIcon));
                if (console != null)
                {
                    sprite = console.Image.sprite;
                }
                else
                {
                    sprite = BOTCModPlugin.SkeldAdmin;
                    foreach (var c in ShipStatus.Instance.AllConsoles)
                    {
                        System.Console.WriteLine($"Console: {c.name} with icon {c.UseIcon}");
                    }
                }
            }
            else if (ShipStatus.Instance == null) System.Console.WriteLine("Not yet... (shipstatus null)");
            else System.Console.WriteLine("Not yet... (no consoles)");
            MakeButton(uses: AllOptions.LibrarianTime.Get(), text: "Admin", sprite: sprite);
        }

        [HarmonyPatch(typeof(MapBehaviour), nameof(MapBehaviour.ShowNormalMap))]
        public class MapToAdmin
        {
            public static bool Prefix(MapBehaviour __instance)
            {
                var librarian = PlayerControl.LocalPlayer.Think<Librarian>();
                if (!librarian.Any() || PlayerControl.LocalPlayer.IsDead()) return true;

                foreach (var button in librarian)
                {
                    if (button.Button.uses > 0f)
                    {
                        button.Button.enabled = true;
                        __instance.ShowCountOverlay(true, false, false);
                        button.AdminActive = true;
                        return false;
                    }
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(MapBehaviour), nameof(MapBehaviour.FixedUpdate))]
        public class Cooldown
        {
            public static void Postfix(MapBehaviour __instance)
            {
                foreach (var librarian in PlayerControl.LocalPlayer.Think<Librarian>())
                {
                    if (librarian.AdminActive)
                    {
                        librarian.Button.uses -= Time.deltaTime;
                        if (librarian.Button.uses <= 0f)
                        {
                            librarian.Button.uses = 0f;
                            __instance.Close();
                            __instance.ShowNormalMap();
                        }
                    }
                }
            }
        }

        [HarmonyPatch(typeof(MapBehaviour), nameof(MapBehaviour.ShowCountOverlay))]
        public class SetDrunk
        {
            public static void Postfix(MapBehaviour __instance)
            {
                foreach (var librarian in PlayerControl.LocalPlayer.Think<Librarian>())
                {
                    for (var i = 0; i < __instance.countOverlay.CountAreas.Count; i++)
                    {
                        librarian.DrunkDiffs.Add(1-2*Randy.Rand.Next(1));
                    }
                }
            }
        }

        [HarmonyPatch(typeof(MapCountOverlay), nameof(MapCountOverlay.Update))]
        public class DrunkAdmin
        {
            public static void Postfix(MapCountOverlay __instance)
            {
                if (PlayerControl.LocalPlayer.Think<Librarian>().Any())
                {
                    for (var i = 0; i < __instance.CountAreas.Count; i++)
                    {
                        int objects = 0;
                        var thing = ShipStatus.Instance.FastRooms[__instance.CountAreas[i].RoomType].roomArea.OverlapCollider(__instance.filter, __instance.buffer);
                        for (var j = 0; j < thing; j++)
                        {
                            var obj = __instance.buffer[j];
                            PlayerControl player = obj.GetComponent<PlayerControl>();
                            if (obj.tag == "DeadBody" || (player && player.Data != null && !player.Data.Disconnected && !player.Data.IsDead && !player.AmOwner))
                            {
                                objects++;
                            }
                        }
                        objects /= 2; // (For some reason things count double)
                        if (objects > 0)
                        {
                            int[] param = [objects, i];
                            objects = (int)PlayerControl.LocalPlayer.Think<Librarian>().First().GetInfo(param);
                            __instance.CountAreas[i].UpdateCount(objects);
                        }
                    }
                }
            }
        }

        [HarmonyPatch(typeof(MapBehaviour), nameof(MapBehaviour.Close))]
        public class CloseAdmin
        {
            public static void Postfix()
            {
                foreach (var librarian in PlayerControl.LocalPlayer.Think<Librarian>())
                {
                    librarian.DrunkDiffs.Clear();
                    librarian.AdminActive = false;
                }
            }
        }

        [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CompleteTask))]
        public class UpTimer
        {
            public static void Postfix(PlayerControl __instance)
            {
                if (__instance.IsDead()) return;
                foreach (var librarian in __instance.Think<Librarian>()) librarian.Button.uses += AllOptions.LibrarianUp.Get();
            }
        }

        public override object GetTrueInfo(object param = null)
        {
            return ((int[])param)[0];
        }

        public override object GetFalseInfo(object param = null)
        {
            var k = (int[])param;
            return k[0]+DrunkDiffs[k[1]];
        }

        public override void AbilityHUD(HudManager __instance)
        {
            if (!MapBehaviour.Instance)
            {
                Button.enabled = false;
                Button.instance.SetDisabled();
            }
            if (Button.sprite == BOTCModPlugin.SkeldAdmin)
            {
                List<ImageNames> adminSp = [ImageNames.AdminMapButton, ImageNames.AirshipAdminButton, ImageNames.MIRAAdminButton, ImageNames.PolusAdminButton];
                if (ShipStatus.Instance != null && ShipStatus.Instance.AllConsoles.Any())
                {
                    var console = ShipStatus.Instance.AllConsoles.FirstOrDefault(c => adminSp.Contains(c.UseIcon));
                    if (console != null)
                    {
                        System.Console.WriteLine("Got it!");
                        Button.sprite = console.Image.sprite;
                    }
                    else
                    {
                        foreach (var c in ShipStatus.Instance.AllConsoles)
                        {
                            //System.Console.WriteLine($"Console: {c.name} with icon {c.UseIcon}");
                        }
                    }
                }
                else if (ShipStatus.Instance == null) System.Console.WriteLine("Not yet... (shipstatus null)");
                else System.Console.WriteLine("Not yet... (no consoles)");
            }
        }

        public override void BPress()
        {
            Button.uses++; // override the default uses code
            if (AdminActive || !MapBehaviour.Instance) return;
            MapBehaviour.Instance.ShowCountOverlay(true, false, false);
            AdminActive = true;
        }
    }
}
