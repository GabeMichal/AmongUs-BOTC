using AmongUs.GameOptions;
using BOTCMod.CustomOptions;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace BOTCMod
{
    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
    internal static class DisplayRoles
    {
        public static TextMeshPro RoleList;

        public static void Postfix(HudManager __instance)
        {
            if (AmongUsClient.Instance?.GameState != InnerNet.InnerNetClient.GameStates.Joined) return;
            if (GameOptionsManager.Instance.CurrentGameOptions.GameMode == GameModes.HideNSeek) return;

            var pingTracker = Object.FindObjectOfType<PingTracker>(true);
            if (pingTracker == null)
                return;

            if (RoleList != null)
            {
                Object.Destroy(RoleList.gameObject);
                RoleList = null;
            }

            RoleList = Object.Instantiate(pingTracker.GetComponent<TextMeshPro>(), __instance.transform);
            if (RoleList != null)
            {
                string rolelist = string.Empty;
                PlayerManager.ActiveRoles = [];

                for (int i = 0; i < AllOptions.ActiveRoles.Count; i++)
                {
                    if (AllOptions.ActiveRoles[i].Get())
                    {
                        PlayerManager.ActiveRoles.Add(RoleStuff.AllRoles[i]);
                        rolelist += $"{AllOptions.ActiveRoles[i].Name}\n";
                    }
                }

                RoleList.alignment = TextAlignmentOptions.TopLeft;
                RoleList.verticalAlignment = VerticalAlignmentOptions.Top;
                RoleList.transform.localPosition = new Vector3(-4.9f, 2.9f, 0);
                RoleList.fontSize = RoleList.fontSizeMin = RoleList.fontSizeMax = 3f;

                RoleList.text = $"<color=#FFD700>Enabled Characters:</color>\n{rolelist}";
                RoleList.enabled = true;

                if (!AllOptions.OverrideOutsiders.Get())
                {
                    float outsiderCount = (PlayerControl.AllPlayerControls.Count - 1) % 3;
                    if (AllOptions.OutsiderCount.Get() != outsiderCount)
                    {
                        AllOptions.OutsiderCount.Set(outsiderCount);
                    }
                }    
            }
        }
    }

    [HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.OnDestroy))]
    internal static class HideRoleListInIntroCutscene
    {
        private static void Postfix()
        {
            if (DisplayRoles.RoleList != null)
            {
                DisplayRoles.RoleList.enabled = false;
            }
        }
    }

    [HarmonyPatch(typeof(LobbyBehaviour), nameof(LobbyBehaviour.Start))]
    internal static class RevealRoleListInLobby
    {
        private static void Postfix()
        {
            if (DisplayRoles.RoleList != null)
            {
                DisplayRoles.RoleList.enabled = true;
            }
        }
    }
}
