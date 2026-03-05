using AmongUs.GameOptions;
using BOTCMod.CustomOptions;
using BOTCMod.Enums;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BOTCMod.TroubleBrewing
{
    internal class Chef : Role
    {
        public Vector2 DKLocation = Vector2.zero;
        public List<Vector2> bodyLocations = [];
        public float timer = 0f;

        public Chef() : base() 
        {
            ImposterText = "Find Imposters Killing Together";
            TaskText = "Find detected double kills";
        }

        public void AddBody(PlayerControl newBody)
        {
            if (!Owner.HasAbility) return;
            DKLocation = (Vector2)GetInfo(newBody);
            bodyLocations.Add(newBody.GetTruePosition());
        }

        public override object GetTrueInfo(object param = null)
        {
            var newBody = (PlayerControl)param;
            var oldBody = bodyLocations.Where(b => Vector2.Distance(newBody.GetTruePosition(), b) < 1f);
            if (!oldBody.Any()) return Vector2.zero;
            return (newBody.GetTruePosition()+oldBody.Last()) / 2;
        }

        public override object GetFalseInfo(object param = null)
        {
            var newBody = (PlayerControl)param;
            var oldBody = bodyLocations.Where(b => Vector2.Distance(newBody.GetTruePosition(), b) < 1f);
            if (bodyLocations.Count % 2 == 1 && !oldBody.Any()) return newBody.GetTruePosition();
            return Vector2.zero;
        }

        public override void MeetingEnd()
        {
            DKLocation = Vector2.zero;
            bodyLocations.Clear();
        }

        public override void AbilityHUD(HudManager __instance)
        {
            // If a sabotage is active, no beeping
            var system = ShipStatus.Instance.Systems[SystemTypes.Sabotage].Cast<SabotageSystemType>();
            if (system.AnyActive)
            {
                var map = GameOptionsManager.Instance.currentNormalGameOptions.GetByte(ByteOptionNames.MapId);
                if (PlayerManager.AllSabs(map)[0..3].Any()) return;
            }
            if (DisplayRoles.RoleList.enabled) return;

            //foreach (var chef in PlayerControl.LocalPlayer.CanDo<Chef>())
            if (PlayerControl.LocalPlayer.Get()?.Char is Chef chef)
            {
                if (!chef.Owner.HasAbility || chef.DKLocation == Vector2.zero)
                {
                    if (__instance.FullScreen)
                    {
                        var fullScreen = __instance.FullScreen;
                        fullScreen.enabled = false;
                        fullScreen.gameObject.active = false;
                    }
                    return;
                }

                var max = Mathf.Lerp(AllOptions.ChefMaxOpacity.Get(), 0f, Vector2.Distance(PlayerControl.LocalPlayer.GetTruePosition(), chef.DKLocation) / AllOptions.ChefMaxRange.Get());
                var opacity = max * (1 - Mathf.Cos(chef.timer * Mathf.PI)) / 2f;
                chef.timer += Time.deltaTime;

                if (__instance.FullScreen)
                {
                    var fullScreen = __instance.FullScreen;
                    fullScreen.enabled = true;
                    fullScreen.gameObject.active = true;
                    var badColor = RoleStuff.ColorTypes[CharTypes.Demon];
                    badColor.a = opacity;
                    fullScreen.color = badColor;
                    badColor.a = 1f;
                }
            }
        }
    }
}
