using AmongUs.GameOptions;
using BOTCMod.TroubleBrewing;
using BOTCMod.Enums;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BOTCMod
{
    internal class BOTCPlayer
    {
        public PlayerControl Player { get; }
        public Role Char { get; set; }
        public Type bluff { get; set; }
        public List<byte> ClosestPlayers { get; set; }
        public int Drinks { get; set; }
        public bool HasAbility { get; set; }
        public List<Role> Is { get; set; }
        public bool IsDead => Player.Data.IsDead;
        public bool IsCrewmate => Player.Data.Role.TeamType == RoleTeamTypes.Crewmate;
        public float KillCooldown;
        public float MaxCooldown;
        public static float KillDistance = 2f;

        public BOTCPlayer(PlayerControl player)
        {
            Player = player;
            Char = null;
            bluff = null;
            ClosestPlayers = [];
            Drinks = 0;
            HasAbility = true;
            Is = [];
            MaxCooldown = GameOptionsManager.Instance.currentNormalGameOptions.KillCooldown;
            KillCooldown = MaxCooldown;
        }

        public List<Role> Abilities()
        {
            return Char.Abilities();
        }

        public List<T> Think<T>() where T : Role
        {
            return Char.Think<T>();
        }

        public List<T> CanDo<T>() where T : Role
        {
            return [.. PlayerManager.Find<T>().Where(r => r.Owner == this)];
        }

        public void ChangeTeam()
        {
            Player.Data.Role.TeamType = IsCrewmate ? RoleTeamTypes.Impostor : RoleTeamTypes.Crewmate;
            RoleManager.Instance.SetRole(Player, IsCrewmate ? RoleTypes.Crewmate : RoleTypes.Impostor);
            Char.Rpc(CustomRPCs.ChangeTeam);
        }

        public void ChangeChar(Type newChar, bool preserve = false)
        {
            Char.Rpc(CustomRPCs.ChangeChar, newChar, preserve);
            Char = newChar.ToRole(this);
            int id;
            if (preserve)
            {
                Is.Add(Char);
                for (int i = PlayerControl.AllPlayerControls.Count; ; i++)
                    if (!PlayerManager.Roles.ContainsKey(i))
                    {
                        id = i;
                        break;
                    }
            }
            else
            {
                id = Is[0].Id;
                foreach (var ability in Is) PlayerManager.Roles.Remove(ability.Id);
                Is = [Char];
            }
            Char.Id = id;
            PlayerManager.Roles[id] = Char;
            System.Console.WriteLine($"Registered role {Char.Name} with ID {id}");
            if (Player == PlayerControl.LocalPlayer) Player.SetTaskText();
        }

        public void HUD(HudManager __instance)
        {
            if (PlayerManager.InMeeting) return;
            if ((!__instance.UseButton.isActiveAndEnabled && !__instance.PetButton.isActiveAndEnabled)
                    || MeetingHud.Instance || AmongUsClient.Instance.GameState != InnerNet.InnerNetClient.GameStates.Started) return;
            if (!HasAbility) return;

            Char.LoadButton();
            Char.AbilityHUD(__instance);
            if (!IsCrewmate) KillHUD(__instance);

            // Set outline colors for selections
            HashSet<byte> targets = [];
            if (Char.Button != null && Char.Button.target != null) targets.Add(Char.Button.target.Player.PlayerId);
            if (Char is Empath emp && emp.NearbyPlayers.Count < 3) foreach (var p in emp.NearbyPlayers) targets.Add(p);
            if (__instance.KillButton.isActiveAndEnabled && __instance.KillButton.currentTarget is PlayerControl kill) targets.Add(kill.PlayerId);
            foreach (var target in PlayerControl.AllPlayerControls)
            {
                if (targets.Contains(target.PlayerId))
                {
                    target.cosmetics.currentBodySprite.BodySprite.material.SetFloat("_Outline", 2f);
                    target.cosmetics.currentBodySprite.BodySprite.material.SetColor("_OutlineColor", IsCrewmate.ToColor());
                }
                else target.cosmetics.currentBodySprite.BodySprite.material.SetFloat("_Outline", 0f);
            }
        }

        public void KillHUD(HudManager __instance)
        {
            KillCooldown -= Time.deltaTime;
            if (KillCooldown < 0) KillCooldown = 0;
            HudManager.Instance.KillButton.gameObject.SetActive(true);
            __instance.KillButton.buttonLabelText.gameObject.SetActive(true);
            __instance.KillButton.SetCoolDown(KillCooldown, MaxCooldown);
            if (KillCooldown <= 0)
            {
                __instance.KillButton.isCoolingDown = false;
            }
            else
            {
                __instance.KillButton.isCoolingDown = true;
            }
        }

        public bool CanKill(BOTCPlayer player)
        {
            if (this.IsDrunk()) return false;

            /*if (CanDo<FangGu>().Any() && RoleStuff.RoleTypeMap[player.Char.GetType()] == CharTypes.Outsider) // TODO: Probably shouldn't go here
            {
                if (player.CanKill(this))
                {
                    player.ChangeChar(typeof(FangGu));
                    if (player.IsCrewmate) player.ChangeTeam();
                    player.Player.RpcMurderPlayer(PlayerControl.LocalPlayer, true);
                    return false;
                }
            }*/

            if (player.Char is Soldier s && s.active) return false;
            if (PlayerManager.Find<Monk>().Where(m => m.Protected == player).Any()) return false;
            /*if (player.IsCrewmate)
            {
                foreach (var lady in PlayerManager.Find<TeaLady>())
                {
                    if (lady.IsDrunk()) continue;
                    var myPosition = lady.Owner.Player.GetTruePosition();
                    var closestPlayers = PlayerManager.Players.Values.Where(p => !p.Player.Data.IsDead).OrderBy(p => Vector2.Distance(myPosition, p.Player.GetTruePosition())).ToList();
                    List<BOTCPlayer> safePlayers = [closestPlayers[0], closestPlayers[1]];

                    if (!safePlayers.Select(p => p.IsCrewmate).Contains(false) && safePlayers.Contains(player))
                        return false;
                }
            }*/

            return true;
        }

        [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcMurderPlayer))]
        public class MurderPlayer
        {
            public static void Postfix(PlayerControl __instance, PlayerControl target)
            {
                var killed = target.Get();

                /*foreach (var vigor in __instance.CanDo<Vigormortis>())
                {
                    vigor.LastKilled = killed.Char.GetType().ToRole(vigor.Owner);
                    if (!killed.IsCrewmate)
                    {
                        killed.HasAbility = true;
                        vigor.KeptAbility.Add(target.PlayerId);
                        vigor.Owner.KillCooldown *= (vigor.KeptAbility.Count + 1) / vigor.KeptAbility.Count;
                    }
                }

                if (__instance.CanDo<Lycanthrope>().Any())
                {
                    foreach (var imp in PlayerManager.Find(false))
                    {
                        imp.KillCooldown = imp.MaxCooldown;
                        foreach (var b in imp.AllButtons()) b.Cooldown = b.MaxCooldown;
                    }
                }*/

                //foreach (var raven in target.CanDo<Ravenkeeper>())
                if (target.Get()?.Char is Ravenkeeper raven)
                {
                    raven.Murderer = __instance.PlayerId;
                    raven.Rpc(CustomRPCs.RavenKill, __instance);
                }

                //foreach (var chef in PlayerControl.LocalPlayer.CanDo<Chef>())
                if (PlayerControl.LocalPlayer.Get()?.Char is Chef chef) chef.AddBody(target);

                /*foreach (var mother in PlayerManager.Find<Grandmother>().Where(g => g.Grandchild == target))
                    mother.Owner.Player.RpcMurderPlayer(mother.Owner.Player, true);

                Hatter.Button.uses += __instance.CanDo<Hatter>().Count;*/

                var closestPlayers = PlayerManager.Players.Values.Where(p => !p.Player.Data.IsDead && p.Player != target).OrderBy(
                        p => Vector2.Distance(p.Player.GetTruePosition(), target.GetTruePosition())).Select(p => p.Player.PlayerId).ToList();
                if (closestPlayers.Count < 2) return;
                killed.ClosestPlayers = closestPlayers.GetRange(0, 2);
                target.Get().Char.Rpc(CustomRPCs.KillInfo, closestPlayers[0], closestPlayers[1]);

                //if (target.CanDo<Sage>().Any() && !target.IsDrunk()) __instance.CmdReportDeadBody(target.Data);
            }
        }

        [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.FixedUpdate))]
        public class NameChange
        {
            public static void Postfix(PlayerControl __instance)
            {
                var player = __instance.Get();
                if (player == null) return;

                // Change name's name
                if (player.Player == PlayerControl.LocalPlayer)
                {
                    __instance.cosmetics.nameText.text = __instance.Data.PlayerName + "\n" + player.Char.Name;
                }
                else
                {
                    __instance.cosmetics.nameText.text = __instance.Data.PlayerName;
                    if (PlayerControl.LocalPlayer.Get()?.Char is Butler b && b.Master == __instance.PlayerId)
                    //if (PlayerControl.LocalPlayer.Think<Butler>().Where(b => b.Master == __instance.PlayerId).Any())
                        __instance.cosmetics.nameText.text += " (Master)";
                    /*if (PlayerControl.LocalPlayer.Data.Role.IsImpostor)
                    {
                        foreach (var juggler in __instance.CanDo<Juggler>())
                        {
                            if (!juggler.Used) __instance.cosmetics.nameText.text += " (Juggling)";
                        }
                    }
                    if (__instance.CanDo<EvilTwin>().Where(e => e.Twin == PlayerControl.LocalPlayer.PlayerId).Any()
                        || PlayerControl.LocalPlayer.Think<EvilTwin>().Where(e => e.Twin == __instance.PlayerId).Any())
                        __instance.cosmetics.nameText.text += "\n" + player.Char;*/
                }

                // REPLACE WITH ACTUAL RAVEN SWARM AT SOME POINT
                foreach (var ravenkeeper in PlayerManager.Find<Ravenkeeper>())
                {
                    if (ravenkeeper.Murderer == __instance.PlayerId && ravenkeeper.Timer > 0f)
                    {
                        ravenkeeper.Timer -= Time.deltaTime;
                        __instance.cosmetics.nameText.color = Color.black;
                        return;
                    }
                }

                // Hide zombies
                /*if (PlayerManager.Find<Zombuul>().Where(z => z.Zombie == __instance.Get()).Any())
                {
                    if (PlayerControl.LocalPlayer.Data.IsDead || PlayerControl.LocalPlayer.Data.Role.IsImpostor || PlayerControl.LocalPlayer == __instance)
                    {
                        if (PlayerControl.LocalPlayer == __instance)
                        {
                            HudManager.Instance.ReportButton.gameObject.SetActive(false);
                            Minigame.Instance.GetComponent<EmergencyMinigame>().ButtonActive = false;
                        }
                        __instance.gameObject.SetActive(true);
                        // TODO: add zombie sprite or smth
                    }
                    else __instance.gameObject.SetActive(false);
                } // TODO: else return to normal sprite*/

                // Change name's color
                if (player.Player == PlayerControl.LocalPlayer) __instance.cosmetics.nameText.color = player.IsCrewmate.ToColor();
                else if (PlayerControl.LocalPlayer.Data.Role.IsImpostor && (!player.IsCrewmate /*|| player.CanDo<Magician>().Any()) && !PlayerManager.Find<PoppyGrower>().Any(*/)) 
                    __instance.cosmetics.nameText.color = RoleStuff.ColorTypes[CharTypes.Demon];
                else __instance.cosmetics.nameText.color = Color.white;
            }
        }

        [HarmonyPatch(typeof(PlayerVoteArea), nameof(PlayerVoteArea.UpdateOverlay))]
        public class SeeMyRole
        {
            public static void Postfix(PlayerVoteArea __instance)
            {
                var player = __instance.TargetPlayerId.Get();
                __instance.NameText.text = __instance.TargetPlayerId.GetPlayer().PlayerName;
                if (PlayerControl.LocalPlayer.Get()?.Char is Butler butler)
                //foreach (var butler in PlayerControl.LocalPlayer.Think<Butler>())
                {
                    if (__instance.TargetPlayerId == butler.Master && !butler.Owner.IsDead)
                    {
                        __instance.NameText.text += " (Master)";
                    }
                }
                if (PlayerControl.LocalPlayer.Get()?.Char is Empath empath)
                //foreach (var empath in PlayerControl.LocalPlayer?.Think<Empath>())
                {
                    if (empath.EmpathShown.TryGetValue(__instance.TargetPlayerId, out bool Alignment) && empath.Owner.HasAbility)
                    {
                        __instance.NameText.text = Alignment.ToColor().CToString(__instance.NameText.text);
                    }
                }
                /*bool isTwin = PlayerControl.LocalPlayer.Think<EvilTwin>().Concat(player.CanDo<EvilTwin>())
                    .Where(e => e.Twin == PlayerControl.LocalPlayer.PlayerId || e.Twin == __instance.TargetPlayerId).Any();
                var hasDreamt = PlayerControl.LocalPlayer.Think<Dreamer>().SelectMany(d => d.Shown).Where(p => p.Key == __instance.TargetPlayerId);*/
                if (__instance.TargetPlayerId == PlayerControl.LocalPlayer.PlayerId/*|| isTwin || hasDreamt.Any()*/)
                {
                    //if (hasDreamt.Any()) role = hasDreamt.First().Value.ToRole(player);
                    __instance.NameText.text += player.IsCrewmate.ToColor().CToString(player.Char.Name);
                }
                else if (PlayerControl.LocalPlayer.Get()?.Char is Spy || PlayerControl.LocalPlayer.Data.IsDead)
                {
                    __instance.NameText.text += player.IsCrewmate.ToColor().CToString(player.Char.Name + " (" + player.Is[0].Name + ")");
                }

                // Name color
                if (__instance.TargetPlayerId == PlayerControl.LocalPlayer.PlayerId) __instance.NameText.color = player.IsCrewmate.ToColor();
                else if (PlayerControl.LocalPlayer.Data.Role.IsImpostor && (!player.IsCrewmate /*|| player.CanDo<Magician>().Any()) && !PlayerManager.Find<PoppyGrower>().Any(*/)) 
                    __instance.NameText.color = RoleStuff.ColorTypes[CharTypes.Demon];
                else __instance.NameText.color = Color.white;
            }
        }
    }
}
