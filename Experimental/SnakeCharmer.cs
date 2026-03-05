using System.Collections.Generic;

namespace BOTCMod.Characters
{
    internal class SnakeCharmer : Role
    {
        public static List<byte> Poisoned { get; set; } // TODO: probably completely change how this works it's kinda jank

        public SnakeCharmer() : base()
        {
            MakeButton(text: "Charm", canInteract: true);
        }

        public override void BPress()
        {
            if (!Button.target.IsCrewmate)
            {
                Poisoned.Add(Button.target.Player.PlayerId);
                Role ogRole = Owner.Char;
                Owner.ChangeChar(Button.target.Char.GetType());
                Button.target.ChangeChar(ogRole.GetType());
                if (Owner.IsCrewmate == Button.target.IsCrewmate)
                {
                    Owner.ChangeTeam();
                    Button.target.ChangeTeam();
                }
                // TODO: Utils.Rpc(CustomRPCs.SnakeCharm);
            }
            Button = null;
        }

        public override void MeetingEnd()
        {
            MakeButton(text: "Charm", canInteract: true);
        }
    }
}
