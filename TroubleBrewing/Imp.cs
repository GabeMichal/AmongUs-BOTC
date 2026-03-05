using AmongUs.GameOptions;
using BOTCMod.CustomOptions;
using BOTCMod.Enums;
using System.Linq;

namespace BOTCMod.TroubleBrewing
{
    internal class Imp : Role
    {
        public Imp() : base()
        {
            ImposterText = "Transfer Your Demonic Power To A Crewmate";
            TaskText = "Sacrifice your life to turn a crewmate into an imposter";
            MakeButton(text: "Transfer", canInteract: true, avoid: p => !p.IsCrewmate, cooldown: GameOptionsManager.Instance.currentNormalGameOptions.GetFloat(FloatOptionNames.KillCooldown), range: GameOptionsManager.Instance.currentNormalGameOptions.GetInt(Int32OptionNames.KillDistance));
        }

        public override void AbilityHUD(HudManager __instance)
        {
            if (Button != null && PlayerManager.Players.Where(p => !p.Value.Player.Data.IsDead).ToList().Count < 4 && !AllOptions.ImpWorksOn3.Get()) Button = null;
        }

        public override void BPress()
        {
            if (IsDrunk()) return;
            if (!Button.target.CanKill(Owner)) return;
            if (Button.target.IsCrewmate) Button.target.ChangeTeam();
            Button.target.ChangeChar(typeof(Imposter));
            Button.target.Player.RpcMurderPlayer(Owner.Player, true);
        }
    }
}
