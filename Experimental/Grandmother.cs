using System;
using System.Linq;

namespace BOTCMod.Characters
{
    internal class Grandmother : Role
    {
        public PlayerControl Grandchild { get; set; }
        public Type GrandRole { get; set; }

        public Grandmother() : base()
        {
            Grandchild = null;
            GrandRole = null;
        }

        public void Load()
        {
            Grandchild = Randy.List(PlayerManager.Players.Values.Where(p => !p.Player.Data.IsDead && p.IsCrewmate)).Player;
            GrandRole = (Type)GetInfo(Grandchild);
        }

        public override object GetTrueInfo(object param = null)
        {
            return ((byte)param).Get().Char.GetType();
        }

        public override object GetFalseInfo(object param = null)
        {
            var player = ((byte)param).Get();
            return player.GetFalseRole(true);
        }
    }
}
