namespace BOTCMod.Characters
{
    internal class Lycanthrope : Role
    {
        public byte FauxPaw { get; set; }

        public Lycanthrope() : base()
        {
            FauxPaw = (byte)Randy.Rand.Next(PlayerControl.AllPlayerControls.Count);
        }

        public override void AbilityHUD(HudManager __instance)
        {
            __instance.KillButton.gameObject.SetActive(true);
        }
    }
}
