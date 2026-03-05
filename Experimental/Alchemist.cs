using BOTCMod.Enums;
using System.Linq;

namespace BOTCMod.Experimental
{
    internal class Alchemist : Role
    {
        public Role Ability { get; set; }

        public Alchemist() : base()
        {
            Ability = Randy.List(PlayerManager.ActiveRoles.Where(r => RoleStuff.RoleTypeMap[r] == CharTypes.Minion)).ToRole(Owner);
        }
    }
}
