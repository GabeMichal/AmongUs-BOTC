namespace BOTCMod.Characters
{
    internal class Sailor : Role
    {
        public BOTCPlayer Drunk { get; set; }
        public bool SelfDrunk { get; set; }

        public Sailor() : base()
        {
            Drunk = null;
            SelfDrunk = true;
            MakeButton(text: "Drink", canInteract: true);
        }

        public void Drink(BOTCPlayer target = null)
        {
            if (target == null) Drunk.Drinks--;
            else target.Drinks++;
            Drunk = target;
            SelfDrunk = target == null;
            // TODO: Utils.Rpc(CustomRPCs.SailDrink, Owner.Player.PlayerId, Button.target);
        }

        public override void MeetingEnd()
        {
            Drink();
        }

        public override void BPress()
        {
            SelfDrunk = false;
            if (Button.target.IsCrewmate && Randy.Rand.Next(2) == 1 && !IsDrunk())
            {
                Drink(Button.target);
            }
            else SelfDrunk = true;
        }

        public override void AbilityHUD(HudManager __instance)
        {
            if (Button.Cooldown <= 0 && !SelfDrunk) Drink();
            if (IsDrunk() && Drunk != null) Drink();
        }
    }
}
