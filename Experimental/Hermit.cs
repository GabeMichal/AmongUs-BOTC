using System.Collections.Generic;
using System.Linq;
using BOTCMod.Enums;

namespace BOTCMod.Characters
{
    internal class Hermit : Role
    {
        public List<Role> Outsiders { get; set; }

        public Hermit() : base()
        {
            foreach (var outsider in PlayerManager.ActiveRoles.Where(r => RoleStuff.RoleTypeMap[r] == CharTypes.Outsider && r != typeof(Hermit)))
                Outsiders.Add(outsider.ToRole(Owner));
            ImposterText = "John Outsider";
            TaskText = "You have the ability of all Outsider roles";
        }
    }
}
