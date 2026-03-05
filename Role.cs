using BOTCMod.TroubleBrewing;
using BOTCMod.Enums;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BOTCMod
{
    internal abstract class Role
    {
        public BOTCPlayer Owner { get; set; }
        public string Name { get; set; }
        public CharTypes Type { get; set; }
        public bool Vanilla { get; set; }
        public string ImposterText;
        public string TaskText;
        public RoleButton Button { get; set; }
        public static float KillDistance = 2f;
        public int Id { get; set; }

        public Role()
        {
            Name = GetType().Name();
            Type = RoleStuff.RoleTypeMap[GetType()];
            Vanilla = false;
            Button = null;
        }

        public void MakeButton(float uses = -1f, Sprite sprite = null, string text = "", bool canInteract = false, float range = -1f, float cooldown = -1f, Func<BOTCPlayer, bool> avoid = null, Func<BOTCPlayer, bool> skip = null, Type targetType = null)
        {
            sprite ??= BOTCModPlugin.CreateSprite("BOTCMod.Assets." + Name.Replace(" ", "_") + ".png");
            avoid ??= p => p != null;
            skip ??= p => p != null;
            if (range == -1f) range = KillDistance;
            Button = new RoleButton(uses, sprite, text, canInteract, range, this, cooldown, avoid, skip, targetType);
        }

        public virtual void LoadButton()
        {
            if (Button == null) return;
            if (Button.instance == null)
            {
                if (HudManager.Instance.AbilityButton.isActiveAndEnabled)
                {
                    Button.instance = UnityEngine.Object.Instantiate(HudManager.Instance.AbilityButton, HudManager.Instance.AbilityButton.transform.parent);
                }
                else Button.instance = HudManager.Instance.AbilityButton;
            }
            AbilityButton button = Button.instance;
            button.gameObject.SetActive(true);
            if (Button.text != "")
            {
                button.buttonLabelText.gameObject.SetActive(true);
                button.buttonLabelText.text = Button.text;
            }
            if (Button.uses > -1)
            {
                button.SetUsesRemaining((int)Mathf.Ceil(Button.uses));
                if (Button.uses < 0) Button.uses = 0;
            }
            else button.SetInfiniteUses();
            if (Button.sprite != null) button.graphic.sprite = Button.sprite;
            if (Button.canInteract)
            {
                Button.target = Utils.Interact(Button.avoid, Button.skip, Button.range);
                if (HudManager.Instance.KillButton.isActiveAndEnabled)
                {
                    Button.target = HudManager.Instance.KillButton.currentTarget.Get();
                }
            }
            if (Button.MaxCooldown > -1)
            {
                Button.Cooldown -= Time.deltaTime;
                if (Button.Cooldown < 0) Button.Cooldown = 0;
                button.SetCoolDown(Button.Cooldown, Button.MaxCooldown);
            }
            if (Button.MaxCooldown > -1 && Button.Cooldown > 0)
            {
                Button.enabled = false;
                button.isCoolingDown = true;
            }
            else
            {
                button.isCoolingDown = false;
                if (Button.canInteract && Button.target == null) Button.enabled = false;
                else if (Button.uses == 0) Button.enabled = false;
                else Button.enabled = true;
            }
            if (Button.enabled) button.SetEnabled();
            else button.SetDisabled();
        }

        public List<RoleButton> AllButtons()
        {
            /*RoleButton hadikhia = PlayerManager.Find<Al_Hadikhia>().Where(p => p.Owner != Owner).Any() ? Al_Hadikhia.Button : null;
            RoleButton hatter = Owner.IsCrewmate || Hatter.Button == null || Hatter.Button.uses == 0 ? null : Hatter.Button;*/
            return [.. Abilities().Select(a => a.Button)/*.AddItem(hatter).AddItem(hadikhia)*/.Where(a => a != null)];
        }

        [HarmonyPatch(typeof(AbilityButton), nameof(AbilityButton.DoClick))]
        public static class PressButton
        {
            public static void Postfix(AbilityButton __instance)
            {
                if (PlayerControl.LocalPlayer.IsDead()) return;
                var button = PlayerControl.LocalPlayer.Get()?.Char.Button;
                //foreach (var button in PlayerControl.LocalPlayer.Get()?.AllButtons())
                {
                    if (button.instance == __instance)
                    {
                        if (button.canInteract && button.target == null)
                        {
                            System.Console.WriteLine("Button failed because no available interaction target");
                            return;
                        }
                        if (button.MaxCooldown > -1 && button.Cooldown > 0)
                        {
                            System.Console.WriteLine($"Button failed because it is on cooldown ({button.Cooldown}s left)");
                            return;
                        }
                        if (__instance.isCoolingDown)
                        {
                            System.Console.WriteLine("Button failed because its instance is on cooldown");
                            return;
                        }
                        if (button.uses == 0)
                        {
                            System.Console.WriteLine("Button failed because it's out of uses");
                            return;
                        }
                        if (!button.enabled)
                        {
                            System.Console.WriteLine("Button failed because it's not enabled for some other reason");
                            return;
                        }
                        /*if (button.target.CanDo<Goon>().Where(g => g.Guarded).Any())
                        {
                            var goon = button.target.CanDo<Goon>().First(g => g.Guarded);
                            goon.Guarded = false;
                            // goon.Rpc(CustomRPCs.UnGuard);
                            Goon.Drunk = true;
                            PlayerControl.LocalPlayer.Get().Drinks++;
                        }*/
                        button.role.BPress();
                        if (button.uses > 0) button.uses--;
                        if (button.MaxCooldown > -1) button.Cooldown = button.MaxCooldown;
                        /*if (Goon.Drunk) PlayerControl.LocalPlayer.Get().Drinks--;
                        Goon.Drunk = false;*/
                    }
                }
            }
        }

        [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Start))]
        public static class StartMeeting
        {
            public static void Postfix()
            {
                if (PlayerControl.LocalPlayer.IsDead()) return;
                
                // Handle madness death
                /*var mutants = PlayerControl.LocalPlayer.CanDo<Mutant>().Where(m => m.MadRule != null && !m.IsDrunk()).Select(m => m.MadRule);
                var ceres = PlayerManager.Find<Cerenovus>().Where(c => c.Target == PlayerControl.LocalPlayer.PlayerId && c.MadRule != null && !c.IsDrunk()).Select(c => c.MadRule);
                var voteArea = PlayerControl.LocalPlayer.PlayerId.GetVoter();
                foreach (var rule in mutants.Concat(ceres))
                {
                    if (PlayerControl.LocalPlayer.Data.IsDead || rule.Passed()) continue;
                    voteArea.MeetingDie(PlayerControl.LocalPlayer);
                    // TODO: Inform players why they died? Prob not necessary
                    break;
                }*/

                PlayerControl.LocalPlayer.Get()?.Char.MeetingStart();
            }
        }

        [HarmonyPatch(typeof(ExileController), nameof(ExileController.WrapUp))]
        public static class ResetCooldowns
        {
            public static void Postfix()
            {
                if (PlayerControl.LocalPlayer.IsDead()) return;
                var player = PlayerControl.LocalPlayer.Get();
                if (player == null) return;
                player.KillCooldown = player.MaxCooldown;
                if (player.Char.Button.MaxCooldown > -1) player.Char.Button.Cooldown = player.Char.Button.MaxCooldown;
                foreach (var ability in player.Is) ability.MeetingEnd();
            }
        }

        [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.Die))]
        public static class OnDeath
        {
            public static void Postfix(PlayerControl __instance)
            {
                var player = __instance.Get();
                if (player == null) return;
                player.HasAbility = false;
                foreach (var ability in player.Is) ability.Die();
            }
        }

        public virtual void MeetingStart() { }

        public virtual void MeetingEnd() { }

        public virtual void BPress() { }

        public virtual void Die() { }

        public object GetInfo(object param = null)
        {
            if (IsDrunk()) return GetDrunkInfo(param);
            //if (PlayerManager.Find<Vortox>().Any() && RoleStuff.RoleTypeMap[GetType()] == CharTypes.Townsfolk) return GetFalseInfo(param);
            return GetTrueInfo(param);
        }

        public virtual object GetTrueInfo(object param = null)
        {
            return this;
        }

        public virtual object GetFalseInfo(object param = null)
        {
            return this;
        }

        public virtual object GetDrunkInfo(object param = null)
        {
            if (Randy.Rand.Next(2) == 0) return GetTrueInfo(param);
            else return GetFalseInfo(param);
        }
        
        public List<Role> Abilities() // NOTE: outdated
        {
            /*if (!Owner.HasAbility) return [];
            HashSet<Role> abilities = [];
            abilities.Add(this);
            List<Role> toCheck = [];
            if (this is Drunk drunk) toCheck.Add(drunk.IThink);
            if (this is Philosopher philosopher) toCheck.Add(philosopher.Ability);
            if (this is Vigormortis vigormortis) toCheck.Add(vigormortis.LastKilled);
            if (this is Lunatic lunatic) toCheck.Add(lunatic.IThink);
            if (this is Alchemist alchemist) toCheck.Add(alchemist.Ability);
            if (this is Cannibal cannibal) toCheck.Add(cannibal.LastExiled);
            if (this is Hermit hermit) toCheck = [.. toCheck, .. hermit.Outsiders];
            if (!Owner.IsCrewmate && this == Owner.Char)
            {
                //foreach (var boffin in PlayerManager.Ability<Boffin>()) toCheck.Add(boffin.BoffinRole);
            }
            if (LilMonsta.Holder == Owner) abilities.Add(PlayerManager.Roles.Where(r => r.GetType() == typeof(LilMonsta)).FirstOrDefault().Value);

            foreach (var ability in toCheck)
                if (ability != null && !abilities.Contains(ability)) abilities = [.. abilities.Concat(ability.Abilities())];
            return [.. abilities];*/
            return [];
        }

        public List<T> Think<T>() where T : Role
        {
            //if (!Owner.HasAbility && !RoleStuff.DeadRoles.Contains(typeof(T))) return [];
            return [.. Owner.Is.Where(a => a is T).Cast<T>()];
        }

        public List<T> CanDo<T>() where T : Role
        {
            if (IsDrunk()) return [];
            return Think<T>();
        }

        [HarmonyPatch(typeof(KillButton), nameof(KillButton.DoClick))]
        public class PressKill
        {
            public static bool Prefix(KillButton __instance)
            {
                var imposter = PlayerControl.LocalPlayer.Get();
                if (imposter == null) return true;
                if (__instance.currentTarget == null) return false;
                if (imposter.KillCooldown > 0f /*&& !imposter.CanDo<Po>().Where(p => p.Charged > 0).Any()*/) return false;

                /*if (!imposter.CanDo<Po>().Where(p => p.Charged > 0).Any())*/ imposter.KillCooldown = imposter.MaxCooldown;
                if (imposter.Char is Imp imp) imp.Button.Cooldown = imp.Button.MaxCooldown;
                //imposter.CanDo<Imp>().Select(i => i.Button)/*.Concat(imposter.CanDo<Zombuul>().Select(z => z.Button))*/.ToList().ForEach(b => b.Cooldown = b.MaxCooldown);
                /*foreach (var po in imposter.CanDo<Po>().Where(p => p.Charged > 0))
                {
                    po.Charged--;
                    po.ManyKill = DateTime.UtcNow;
                }

                if (__instance.currentTarget.CanDo<Goon>().Where(g => g.Guarded).Any())
                {
                    var goon = __instance.currentTarget.CanDo<Goon>().First(g => g.Guarded);
                    goon.Guarded = false;
                    // goon.Rpc(CustomRPCs.UnGuard);
                    Goon.Drunk = true;
                    imposter.Drinks++;
                }*/

                var canKill = imposter.CanKill(__instance.currentTarget.Get());
                /*if (imposter.CanDo<Lycanthrope>().Where(l => !__instance.currentTarget.Get().IsCrewmate || l.FauxPaw == __instance.currentTarget.PlayerId).Any())
                    canKill = false;
                if (imposter.CanDo<Lunatic>().Any())
                {
                    // TODO: make lunatic think they kill but not actually
                    return false;
                }
                foreach (var had in imposter.CanDo<Al_Hadikhia>())
                {
                    if (canKill && had.CanKill[__instance.currentTarget.PlayerId]) had.KillsFailed.Clear();
                    else if (!imposter.IsDrunk())
                    {
                        if (had.KillsFailed.Count >= 2)
                        {
                            foreach (var p in had.KillsFailed)
                            {
                                if (imposter.CanDo<Lycanthrope>().Where(l => !p.Get().IsCrewmate || l.FauxPaw == p).Any()) continue;
                                if (imposter.CanKill(p.Get())) imposter.Player.RpcMurderPlayer(p.GetPlayer().Object, true);
                            }
                            had.KillsFailed.Clear();
                        }
                        else
                        {
                            had.KillsFailed.Add(__instance.currentTarget.PlayerId);
                            canKill = false;
                        }
                    }
                }

                if (Goon.Drunk) imposter.Drinks--;
                Goon.Drunk = false;*/

                return canKill;
            }
        }

        public virtual void AbilityHUD(HudManager __instance) { }

        public bool IsDrunk() { return Owner != null && Owner.IsDrunk(); }

        [HarmonyPatch(typeof(PlayerControl._CoSetTasks_d__141), nameof(PlayerControl._CoSetTasks_d__141.MoveNext))]
        public static class PlayerControl_SetTasks
        {
            public static void Postfix(PlayerControl._CoSetTasks_d__141 __instance) { __instance.__4__this.SetTaskText(); }
        }
    }
}
