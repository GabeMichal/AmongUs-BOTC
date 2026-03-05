using BOTCMod.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOTCMod.Characters
{
    internal class Zombuul : Role
    {
        public BOTCPlayer Zombie { get; set; }

        public Zombuul() : base()
        {
            Zombie = null;
            MakeButton(text: "Zombify", canInteract: true, cooldown: 30f, avoid: p => p.IsCrewmate && p != Zombie);
        }

        public override void BPress()
        {
            Zombie = Button.target;
            Owner.KillCooldown = Owner.MaxCooldown;
            Owner.Player.RpcMurderPlayer(Zombie.Player, true);
            //this.Rpc(CustomRPCs.Zombify, Zombie);
        }
    }
}
