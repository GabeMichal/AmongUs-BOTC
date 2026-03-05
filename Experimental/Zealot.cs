using HarmonyLib;
using System.Linq;

namespace BOTCMod.Characters
{
    internal class Zealot : Role
    {
        public Zealot() : base()
        {

        }

        [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Update))]
        public class DisableSkip
        {
            public static void Postfix(MeetingHud __instance)
            {
                if (PlayerControl.LocalPlayer.Think<Zealot>().Any())
                {
                    __instance.SkipVoteButton.gameObject.SetActive(false);
                }
            }
        }
    }
}
