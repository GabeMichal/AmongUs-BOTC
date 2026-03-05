using BOTCMod.Enums;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using System.Linq;

namespace BOTCMod.TroubleBrewing
{
    internal class Undertaker : Role
    {
        public Undertaker() : base()
        {
            ImposterText = "Find The Role Of Exiled Players";
            TaskText = "You'll know the role of any exiled player";
        }

        public override object GetTrueInfo(object param = null)
        {
            return ((BOTCPlayer)param).Char.Name;
        }

        public override object GetFalseInfo(object param = null)
        {
            return ((BOTCPlayer)param).GetFalseRole().Name();
        }

        [HarmonyPatch(typeof(TranslationController), nameof(TranslationController.GetString), typeof(StringNames),
            typeof(Il2CppReferenceArray<Il2CppSystem.Object>))]
        public static class TranslationController_GetString
        {
            public static void Postfix(ref string __result, [HarmonyArgument(0)] StringNames name)
            {
                if (ExileController.Instance == null) return;
                switch (name)
                {
                    case StringNames.ExileTextPN:
                    case StringNames.ExileTextSN:
                    case StringNames.ExileTextPP:
                    case StringNames.ExileTextSP:
                        {
                            var undertaker = PlayerControl.LocalPlayer.Get()?.Char;
                            if (ExileController.Instance.initData.networkedPlayer == null || undertaker is not Undertaker || PlayerControl.LocalPlayer.IsDead()) return;

                            var info = ExileController.Instance.initData.networkedPlayer;
                            var role = info.Object.Get();
                            if (role == null) return;
                            var roleName = (string)undertaker.GetInfo(role);
                            __result = $"{info.PlayerName} was the {roleName}.";
                            return;
                        }
                }
            }
        }
    }
}
