using AmongUs.GameOptions;
using BOTCMod.TroubleBrewing;
using BOTCMod.CustomOptions;
using BOTCMod.Enums;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BOTCMod
{
    internal static class PlayerManager
    {
        public static bool InMeeting = false;

        public static Dictionary<Console, Type> ConsoleRoles { get; set; }

        public static Dictionary<byte, BOTCPlayer> Players = [];

        public static Dictionary<int, Role> Roles = [];

        public static List<Type> ActiveRoles = BaseScripts.TroubleBrewing;

        public static BOTCPlayer Register(PlayerControl player)
        {
            var bPlayer = new BOTCPlayer(player);
            Players[player.PlayerId] = bPlayer;
            if (bPlayer.IsCrewmate) bPlayer.Char = new Crewmate();
            else bPlayer.Char = new Imposter();
            bPlayer.Char.Id = player.PlayerId;
            Roles[player.PlayerId] = bPlayer.Char;
            bPlayer.Char.Owner = bPlayer;
            bPlayer.Is = [bPlayer.Char];
            return bPlayer;
        }

        public static BOTCPlayer PickRole(BOTCPlayer player, bool Alignment) // (Really would only be used for Marionette or something like that)
        {
            var matchingRoles = ActiveRoles.Where(r => r.Alignment() == Alignment && !Find(r).Any());
            return GiveRole(player, Randy.List(matchingRoles));
        }

        public static BOTCPlayer PickRole(BOTCPlayer player, CharTypes type)
        {
            //var boffinRoles = Find<Boffin>().Select(b => b.BoffinRole.GetType());
            var matchingRoles = ActiveRoles.Where(rl => RoleStuff.RoleTypeMap[rl] == type && !Find(rl).Any()/* && !boffinRoles.Contains(rl)*/);

            if (!matchingRoles.Any())
            {
                if (type is CharTypes.Townsfolk or CharTypes.Outsider or CharTypes.Crewmate)
                {
                    player.ChangeChar(typeof(Crewmate));
                }
                else
                {
                    player.ChangeChar(typeof(Imposter));
                }
            }
            else player.ChangeChar(Randy.List(matchingRoles));

            return player;
        }

        public static BOTCPlayer GiveRole(BOTCPlayer player, Type role)
        {
            if (!role.IsSubclassOf(typeof(Role)) || player == null) return null;
            player.Char.Rpc(CustomRPCs.ChangeChar, role, false);
            Role newChar = role.ToRole(player);
            player.Char = newChar;
            if (player.Player == PlayerControl.LocalPlayer) player.Player.SetTaskText();
            return player;
        }

        public static BOTCPlayer GiveRole(BOTCPlayer player, Role role) // Probably only used for initial role passing
        {
            if (player == null) return null;
            player.Char = role;
            if (player.Player == PlayerControl.LocalPlayer) player.Player.SetTaskText();
            System.Console.WriteLine($"Registered player {player.Player.Data.PlayerName} with role {role.Name}");
            return player;
        }

        public static void SetTaskText(this PlayerControl player)
        {
            var role = player.Get()?.Char;

            if (role == null) return;
            var task = new GameObject(role.Name + "Task").AddComponent<ImportantTextTask>();
            task.transform.SetParent(player.transform, false);
            task.Text = role.Owner.IsCrewmate.ToColor().CToString($"You are the {role.Name}\n{role.TaskText}");
            task.TaskType = TaskTypes.None;
            if (player.myTasks.Count > 0 && player.myTasks[0].TaskType == TaskTypes.None) player.myTasks[0] = task;
            else player.myTasks.Insert(0, task);
        }

        public static List<BOTCPlayer> Find(bool alignment)
        {
            List<BOTCPlayer> results = [];
            foreach (var player in Players.Values)
            {
                if (player.IsCrewmate == alignment) results.Add(player);
            }
            return results;
        }

        public static List<BOTCPlayer> Find(CharTypes type)
        {
            List<BOTCPlayer> results = [];
            foreach (var player in Players.Values)
            {
                if (player.Char.Type == type) results.Add(player);
            }
            return results;
        }

        public static List<BOTCPlayer> Find(Type role) // Use if you need to find players with a specific character
        {
            List<BOTCPlayer> results = [];
            foreach (var player in Players.Values)
            {
                if (!player.Is.Any()) continue;
                if (player.Is.FirstOrDefault().GetType() == role) results.Add(player);
            }
            return results;
        }

        public static HashSet<T> Find<T>() where T : Role // Use if you need to find players with a specific ability
        {
            return [.. Roles.Where(r => r.Value is T).Select(r => r.Value as T)];
        }


        public static HashSet<T> Ability<T>() where T : Role
        {
            HashSet<T> results = [];
            foreach (var player in Players.Values)
            {
                foreach (var role in player.Is)
                {
                    if (role is T t) results.Add(t);
                }
            }
            return results;
        }

        public static List<T> Think<T>() where T : Role
        {
            return [.. Players.Values.SelectMany(p => p.Think<T>())];
        }

        public static List<T> Think<T>(this PlayerControl player) where T : Role
        {
            if (player == null) return [];
            if (player.Get() == null) return [];
            return player.Get().Think<T>();
        }

        public static List<T> CanDo<T>(this PlayerControl player) where T : Role
        {
            if (player == null) return [];
            if (player.Get() == null) return [];
            return player.Get().CanDo<T>();
        }

        public static BOTCPlayer Get(this PlayerControl player)
        {
            if (player == null) return null;
            return Get(player.PlayerId);
        }

        public static BOTCPlayer Get(this byte playerId)
        {
            if (Players.TryGetValue(playerId, out var botcPlayer)) return botcPlayer;
            return null;
        }

        public static NetworkedPlayerInfo GetPlayer(this byte playerId)
        {
            return GameData.Instance.GetPlayerById(playerId);
        }

        public static PlayerVoteArea GetVoter(this byte playerId)
        {
            return MeetingHud.Instance.playerStates.First(p => p.TargetPlayerId == playerId);
        }

        public static bool IsDead(this PlayerControl player) // Doesn't have an ability because they're dead
        {
            if (player == null) return true;
            return player.Data.IsDead;
        }

        public static bool IsDead(this BOTCPlayer player)
        {
            if (player == null) return true;
            return player.Player.IsDead();
        }

        public static void MeetingDie(this PlayerVoteArea player, PlayerControl killer)
        {
            var networkedPlayer = player.TargetPlayerId.GetPlayer();
            networkedPlayer.Object.Die(DeathReason.Kill, false);
            networkedPlayer.IsDead = true;
            player.AmDead = true;
            player.Overlay.gameObject.SetActive(true);
            player.Overlay.color = Color.white;
            player.XMark.gameObject.SetActive(true);
            player.XMark.transform.localScale = Vector3.one;

            //PlayerControl.LocalPlayer.CanDo<Slayer>().ForEach(s => s.Buttons.Remove(player.TargetPlayerId));
            if (PlayerControl.LocalPlayer.Get()?.Char is Slayer s) s.Buttons.Remove(player.TargetPlayerId);
            MeetingHud.Instance.playerStates.Where(v => v.VotedFor == player.TargetPlayerId).ToList().ForEach(v => v.UnsetVote());

            networkedPlayer.Object.Get().Char.Rpc(CustomRPCs.MeetingDie, killer.PlayerId);
            HudManager.Instance.KillOverlay.ShowKillAnimation(killer.Data, networkedPlayer);
        }

        public static bool IsDrunk(this PlayerControl player)
        {
            if (player == null) return false;
            if (Players.TryGetValue(player.PlayerId, out var botcPlayer))
            {
                return botcPlayer.IsDrunk();
            }
            return false;
        }

        public static bool IsDrunk(this BOTCPlayer player)
        {
            if (player == null) return false;

            if (player.Is.Select(i => i.GetType()).Contains(typeof(Drunk))) return true;
            if (player.Drinks > 0) return true;

            foreach (var recluse in Ability<Recluse>())
            {
                if (player == recluse.Owner || player.IsCrewmate != recluse.Owner.IsCrewmate) continue;
                if (recluse.IsDrunk()) continue;
                /*if (recluse.Owner.IsDead)
                {
                    var vigors = Ability<Vigormortis>().Where(v => v.KeptAbility.Contains(recluse.Owner.Player.PlayerId));
                    if (vigors.Where(v => v.Owner == player).Any()) return false;
                    if (!vigors.Where(v => !v.IsDrunk()).Any()) continue;
                }*/
                if (Vector3.Distance(player.Player.GetTruePosition(), recluse.Owner.Player.GetTruePosition()) < AllOptions.RecluseRange.Get())
                    return true;
            }

            return false;
        }

        public static List<object> Info(this object check)
        {
            if (check is PlayerControl pc)
            {
                var player = pc.Get();
                return [player.IsCrewmate, player.Char.GetType()];
            }
            if (check is Console c)
            {
                return [ConsoleRoles[c].Alignment(), ConsoleRoles[c]];
            }
            return [true, null];
        }

        public static bool SabotageActive(SystemTypes type)
        {
            var systemType = ShipStatus.Instance.Systems[type];
            return type switch
            {
                SystemTypes.Comms => systemType.Cast<HudOverrideSystemType>().IsActive,
                SystemTypes.ShipTasks => ShipStatus.Instance.Systems[SystemTypes.Comms].Cast<HqHudSystemType>().IsActive,
                SystemTypes.Reactor or SystemTypes.Laboratory => systemType.Cast<ReactorSystemType>().IsActive,
                SystemTypes.LifeSupp => systemType.Cast<LifeSuppSystemType>().IsActive,
                SystemTypes.HeliSabotage => systemType.Cast<HeliSabotageSystem>().IsActive,
                SystemTypes.Electrical => systemType.Cast<SwitchSystem>().IsActive,
                SystemTypes.MushroomMixupSabotage => systemType.Cast<MushroomMixupSabotageSystem>().IsActive,
                _ => false,
            };
        }

        public static bool[] AllSabs(byte mapId)
        {
            bool[] outcomes = [];
            // Comms
            if (mapId is 1 or 5) outcomes[0] = SabotageActive(SystemTypes.ShipTasks);
            else outcomes[0] = SabotageActive(SystemTypes.Comms);
            // Reactor
            if (mapId == 2) outcomes[1] = SabotageActive(SystemTypes.Laboratory);
            else if (mapId == 4) outcomes[1] = SabotageActive(SystemTypes.HeliSabotage);
            else outcomes[1] = SabotageActive(SystemTypes.Reactor);
            // O2
            if (mapId is 0 or 1 or 3) outcomes[2] = SabotageActive(SystemTypes.LifeSupp);
            else outcomes[2] = false;
            // Lights/Mushroom mixup
            if (mapId == 5) outcomes[3] = SabotageActive(SystemTypes.MushroomMixupSabotage);
            else outcomes[3] = SabotageActive(SystemTypes.Electrical);

            return outcomes;
        }

        [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Start))]
        public class StartMeetingPatch
        {
            public static void Postfix()
            {
                InMeeting = true;
                System.Console.WriteLine("Meeting started, closing HUD");
            }
        }

        [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Close))]
        public class CloseMeetingPatch
        {
            public static void Postfix()
            {
                InMeeting = false;
                PlayerControl.LocalPlayer.SetTaskText();
                System.Console.WriteLine("Meeting closed, opening HUD");
            }
        }

        [HarmonyPatch(typeof(GameManager), nameof(GameManager.EndGame))]
        public class EndGamePatch
        {
            public static void Postfix()
            {
                InMeeting = true;
                Randy.Rand = new();
                //SnakeCharmer.Poisoned.Clear();
            }
        }

        /*[HarmonyPatch(typeof(GameManager), nameof(GameManager.StartGame))]
        public class StartGamePatch
        {
            public static void Postfix()
            {
                InMeeting = false;
                Role.KillDistance = LegacyGameOptions.KillDistances[GameOptionsManager.Instance.currentNormalGameOptions.GetInt(Int32OptionNames.KillDistance)];
                for (var i = 0; i < ShipStatus.Instance.AllConsoles.Count; i++) ConsoleRoles[ShipStatus.Instance.AllConsoles[i]] = ActiveRoles[i];
                Players.Clear();
                Roles.Clear();
            }
        }*/

        [HarmonyPatch(typeof(GameData))]
        public class Disconnector
        {
            [HarmonyPatch(nameof(GameData.HandleDisconnect), typeof(PlayerControl), typeof(DisconnectReasons))]
            public static void Prefix(PlayerControl player, DisconnectReasons reason)
            {
                if (player == null) return;
                if (player == PlayerControl.LocalPlayer) Players.Clear();
                else
                {
                    System.Console.WriteLine($"Removing player {player.Data.PlayerName} ({player.PlayerId}) due to disconnection.");
                    Players.Remove(player.PlayerId);

                    foreach (var slayer in Find<Slayer>())
                        slayer.Buttons.Remove(player.PlayerId);
                    foreach (var butler in Find<Butler>())
                    {
                        if (butler.Master == player.PlayerId) butler.Master = byte.MaxValue;
                        if (butler.TrueMaster == player.PlayerId) butler.SetMaster(byte.MaxValue);
                    }
                    foreach (var poisoner in Find<Poisoner>())
                        if (poisoner.poisoned.Player == player) poisoner.poisoned = null;
                    foreach (var monk in Find<Monk>())
                        if (monk.Protected.Player == player) monk.Protected = null;
                }
            }
        }
    }
}
