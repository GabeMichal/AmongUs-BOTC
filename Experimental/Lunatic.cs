using BOTCMod.Enums;
using System.Linq;
using BOTCMod.TroubleBrewing;

namespace BOTCMod.Characters
{
    internal class Lunatic : Role
    {
        public Role IThink { get; set; }

        public Lunatic() : base()
        {
            ImposterText = "If you see this, something's gone wrong!";
            TaskText = "If you see this, something's gone wrong!";
            if (PlayerManager.Players.Count == PlayerControl.AllPlayerControls.Count) Load();
        }

        public void Load()
        {
            IThink = Randy.List(PlayerManager.ActiveRoles.Where(r => RoleStuff.RoleTypeMap[r] == CharTypes.Demon && r != typeof(LilMonsta))).ToRole(Owner);
            IThink ??= new Imposter();

            System.Console.WriteLine($"Lunatic thinks they are: {IThink.Name}");
            //if (Owner == null) this.Rpc(CustomRPCs.LunaticLoad, PlayerControl.LocalPlayer, IThink);
            //else this.Rpc(CustomRPCs.LunaticLoad, Owner, IThink);
        }
    }
}
