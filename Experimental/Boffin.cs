using BOTCMod.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BOTCMod.Characters
{
    internal class Boffin : Role
    {
        public Role BoffinRole { get; set; }
        public static List<Type> DisabledRoles = RoleStuff.DeadRoles;

        public Boffin() : base()
        {
            var role = Randy.List(PlayerManager.ActiveRoles.Where(r => RoleStuff.RoleTypeMap[r] == CharTypes.Townsfolk && !RoleStuff.DeadRoles.Contains(r)));
            BoffinRole = role.ToRole(Owner);
            // this.Rpc(CutomRPCs.BoffinRole, role);
        }
    }
}
