using BOTCMod.Enums;
using System;
using System.Linq;

namespace BOTCMod.TroubleBrewing
{
    internal class Drunk : Role
    {
        public Type IThink { get; set; }

        public Drunk() : base()
        {
            ImposterText = "If you see this, something's gone wrong!";
            TaskText = "If you see this, something's gone wrong!";
        }

        /*public void Load()
        {
            var emptyRoles = PlayerManager.ActiveRoles.Where(r => RoleStuff.RoleTypeMap[r] == CharTypes.Townsfolk && !PlayerManager.Find(r).Any());

            if (!emptyRoles.Any()) IThink = typeof(Crewmate);
            else IThink = Randy.List(emptyRoles);

            System.Console.WriteLine($"Drunk thinks they are: {IThink.Name()}");
            this.Rpc(CustomRPCs.DrunkLoad, IThink);

            var oldIs = Owner.Is.ToArray();
            Owner.ChangeChar(IThink, true);
            Owner.Is = [.. Owner.Is, .. oldIs];
        }*/
    }
}
