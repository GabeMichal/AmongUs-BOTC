using System.Linq;

namespace BOTCMod.Characters
{
    internal class Ogre : Role
    {
        public BOTCPlayer Friend { get; set; }

        public Ogre() : base()
        {
            Friend = null;
            MakeButton(text: "Friend", canInteract: true);
        }

        public override void BPress()
        {
            Friend = Button.target;
            Button = null;
        }

        public override void MeetingStart()
        {
            if (Friend == null)
            {
                Friend = Randy.List(PlayerManager.Players.Values.Where(p => !p.Player.Data.IsDead));
                Button = null;
            }
        }
    }
}
