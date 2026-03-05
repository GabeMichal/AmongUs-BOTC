using AmongUs.GameOptions;
using BOTCMod.CustomOptions;
using BOTCMod.Enums;
using BOTCMod.TroubleBrewing;
using HarmonyLib;
using Hazel;
using Reactor.Utilities;
using Reactor.Utilities.Extensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace BOTCMod
{
    internal static class Utils
    {
        public static void MurderPlayer(PlayerControl killer, PlayerControl target, bool jump = true)
        {
            if (target == null || killer == null) return;
            if (!target.Data.IsDead)
            {
                if (target.AmOwner)
                {
                    try
                    {
                        if (Minigame.Instance)
                        {
                            Minigame.Instance.Close();
                            Minigame.Instance.Close();
                        }

                        /*if (MapBehavior.Instance)
                        {
                            MapBehavior.Instance.Close();
                            MapBehavior.Instance.Close();
                        }*/
                    }
                    catch { }

                    HudManager.Instance.KillOverlay.ShowKillAnimation(killer.Data, target.Data);
                    HudManager.Instance.ShadowQuad.gameObject.SetActive(false);
                }

                if (jump) killer.MyPhysics.StartCoroutine(killer.KillAnimations.Random().CoPerformKill(killer, target));
                else killer.MyPhysics.StartCoroutine(killer.KillAnimations.Random().CoPerformKill(target, target));
            }
        }

        public static PlayerControl Interact(HudManager __instance, object avoid = null, object skip = null, float range = 2f)
        {
            __instance.AbilityButton.gameObject.SetActive(true);
            __instance.AbilityButton.buttonLabelText.gameObject.SetActive(true);
            __instance.AbilityButton.canInteract = true;

            PlayerControl target = null;
            float distance = float.MaxValue;
            foreach (var player in PlayerManager.Players.Values)
            {
                if (player.Player == PlayerControl.LocalPlayer) continue;
                if (avoid is bool && player.IsCrewmate == (bool)avoid) continue;
                else if (avoid is PlayerControl && player.Player == (PlayerControl)avoid) continue;
                else if (avoid is byte && player.Player.PlayerId == (byte)avoid) continue;
                if (skip is bool && player.IsCrewmate == (bool)skip) continue;
                else if (skip is PlayerControl && player.Player == (PlayerControl)skip) continue;
                else if (skip is byte && player.Player.PlayerId == (byte)skip) continue; 

                float dist = Vector2.Distance(PlayerControl.LocalPlayer.GetTruePosition(), player.Player.GetTruePosition());
                if (dist < distance && dist <= range && !player.Player.Data.IsDead)
                {
                    target = player.Player;
                    distance = dist;
                }
            }
            if (target == null && skip != null)
            {
                foreach (var player in PlayerManager.Players.Values)
                {
                    if (player.Player == PlayerControl.LocalPlayer) continue;
                    if (skip is bool && player.IsCrewmate != (bool)skip) continue;
                    else if (skip is PlayerControl && player.Player != (PlayerControl)skip) continue;
                    else if (skip is byte && player.Player.PlayerId != (byte)skip) continue;

                    float dist = Vector2.Distance(PlayerControl.LocalPlayer.GetTruePosition(), player.Player.GetTruePosition());
                    if (dist < distance && dist <= range && !player.Player.Data.IsDead)
                    {
                        target = player.Player;
                        distance = dist;
                    }
                }
            }
            if (target == null) return null;
            return target;
        }

        public static BOTCPlayer Interact(Func<BOTCPlayer, bool> avoid, Func<BOTCPlayer, bool> skip, float range)
        {
            BOTCPlayer target = null;
            float distance = float.MaxValue;
            foreach (var player in PlayerManager.Players.Values)
            {
                if (player.Player == PlayerControl.LocalPlayer || player.Player.Data.IsDead) continue;
                if (avoid(player) || skip(player)) continue;

                Vector2 position = player.Player.GetTruePosition();
                float dist = Vector2.Distance(PlayerControl.LocalPlayer.GetTruePosition(), position);
                if (dist < distance)
                {
                    target = player;
                    distance = dist;
                }
            }
            if (target == null && skip != null)
            {
                foreach (var player in PlayerManager.Players.Values)
                {
                    if (player.Player == PlayerControl.LocalPlayer || player.Player.Data.IsDead) continue;
                    if (skip(player)) continue;

                    Vector2 position = player.Player.GetTruePosition();
                    float dist = Vector2.Distance(PlayerControl.LocalPlayer.GetTruePosition(), position);
                    if (dist < distance)
                    {
                        target = player;
                        distance = dist;
                    }
                }
            }
            if (target == null) return null;
            System.Console.WriteLine($"Closest Player: {target.Player.name} in range {distance}");
            if (distance <= range) return target;
            return null;
        }

        public static IEnumerator EndGame(bool winningTeam, bool delay)
        {
            if (GameManager.Instance == null) yield break;
            GameOverReason reason = winningTeam ? GameOverReason.CrewmatesByVote : GameOverReason.ImpostorsByVote;
            if (delay) yield return new WaitForSeconds(7f);
            GameManager.Instance.RpcEndGame(reason, false);
        }

        public static IEnumerator FlashCoroutine(Color color, float waitFor = 1f, float alpha = 0.3f)
        {
            color.a = alpha;
            if (HudManager.InstanceExists && HudManager.Instance.FullScreen)
            {
                var fullScreen = HudManager.Instance.FullScreen;
                fullScreen.enabled = true;
                fullScreen.gameObject.active = true;
                fullScreen.color = color;
            }

            yield return new WaitForSeconds(waitFor);

            if (HudManager.InstanceExists && HudManager.Instance.FullScreen)
            {
                var fullScreen = HudManager.Instance.FullScreen;
                if (fullScreen.color.Equals(color))
                {
                    fullScreen.color = new Color(1f, 0f, 0f, 0.37254903f);
                    fullScreen.gameObject.SetActive(false);
                }
            }
        }

        public static byte[] ReadArray(this MessageReader reader)
        {
            var size = reader.ReadInt32();
            byte[] data = new byte[size];
            for (var i = 0; i < size; i++)
            {
                data[i] = reader.ReadByte();
            }
            return data;
        }

        public static Role ReadRole(this MessageReader reader)
        {
            var owner = GetInfo<BOTCPlayer>(reader);
            var type = GetInfo<Type>(reader);
            var id = GetInfo<int>(reader);
            var role = type.ToRole(owner);
            role.Id = id;
            return role;
        }

        public static T GetInfo<T>(MessageReader reader)
        {
            object info = null;
            if (typeof(T) == typeof(byte)) info = reader.ReadByte();
            else if (typeof(T) == typeof(BOTCPlayer)) info = reader.ReadByte().Get();
            else if (typeof(T) == typeof(PlayerControl)) info = reader.ReadByte().GetPlayer().Object;
            else if (typeof(T) == typeof(NetworkedPlayerInfo)) info = reader.ReadByte().GetPlayer();
            else if (typeof(T) == typeof(PlayerVoteArea)) info = reader.ReadByte().GetVoter();
            else if (typeof(T) == typeof(Role)) info = PlayerManager.Roles[reader.ReadInt32()];
            else if (typeof(T) == typeof(Type)) info = RoleStuff.AllRoles[reader.ReadInt32()];
            else if (typeof(T) == typeof(bool)) info = reader.ReadBoolean();
            else if (typeof(T) == typeof(int)) info = reader.ReadInt32();
            else if (typeof(T) == typeof(string)) info = reader.ReadString();
            else if (typeof(T) == typeof(byte[]) || typeof(T) == typeof(List<byte>)) info = reader.ReadArray();
            else if (typeof(T).IsEnum) info = Enum.ToObject(typeof(T), reader.ReadByte());
            else System.Console.WriteLine("Type not found: " + typeof(T).Name);
            return (T)info;
        }

        [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.HandleRpc))]
        public static class HandleRpc
        {
            public static void Postfix(PlayerControl __instance, byte callId, MessageReader reader)
            {
                if (callId != (byte)CustomRPCs.SendRpc) return;

                var rpcId = GetInfo<CustomRPCs>(reader);
                System.Console.WriteLine($"Received RPC: {rpcId}");

                if (rpcId == CustomRPCs.Register)
                {
                    PlayerManager.Players.Clear();
                    PlayerManager.Roles.Clear();
                    PlayerManager.InMeeting = false;
                    Role.KillDistance = LegacyGameOptions.KillDistances[GameOptionsManager.Instance.currentNormalGameOptions.GetInt(Int32OptionNames.KillDistance)];

                    foreach (var p in PlayerControl.AllPlayerControls) PlayerManager.Register(p);
                    reader.ReadInt32(); // Get rid of the garbage roleFrom byte
                    return;
                }
                if (rpcId == CustomRPCs.SyncSettings)
                {
                    CustomOptions.Rpc.ReceiveRpc(reader, reader.BytesRemaining > 8);
                    return;
                }

                NetworkedPlayerInfo nPlayer = null;
                BOTCPlayer bPlayer = null;
                Type type = null;
                PlayerVoteArea voteArea = null;
                Role roleFrom = GetInfo<Role>(reader);
                BOTCPlayer cameFrom = roleFrom.Owner;

                switch (rpcId)
                {
                    case CustomRPCs.GiveBluff:
                        type = GetInfo<Type>(reader);
                        cameFrom.bluff = type;
                        if (cameFrom.Player == PlayerControl.LocalPlayer) HudManager.Instance.Chat.AddChat(cameFrom.Player, $"You can bluff as: {type.Name()}", false);
                        break;
                    case CustomRPCs.KillInfo:
                        List<byte> closest = [GetInfo<byte>(reader), GetInfo<byte>(reader)];
                        foreach (var chef in PlayerControl.LocalPlayer.Think<Chef>()) chef.AddBody(cameFrom.Player);
                        cameFrom.ClosestPlayers = closest;
                        /*Savant.BodyTimes[cameFrom.Player.PlayerId] = DateTime.UtcNow;
                        Hatter.Button.uses += cameFrom.CanDo<Hatter>().Count;*/
                        break;
                    case CustomRPCs.MeetingDie:
                        cameFrom.Player.Die(DeathReason.Kill, false);
                        cameFrom.Player.Data.IsDead = true;
                        voteArea = cameFrom.Player.PlayerId.GetVoter();
                        voteArea.AmDead = true;
                        voteArea.Overlay.gameObject.SetActive(true);
                        voteArea.Overlay.color = Color.white;
                        voteArea.XMark.gameObject.SetActive(true);
                        voteArea.XMark.transform.localScale = Vector3.one;

                        //PlayerControl.LocalPlayer.CanDo<Slayer>().ForEach(s => s.Buttons.Remove(voteArea.TargetPlayerId));
                        if (PlayerControl.LocalPlayer.Get()?.Char is Slayer s) s.Buttons.Remove(voteArea.TargetPlayerId);
                        MeetingHud.Instance.playerStates.Where(v => v.VotedFor == voteArea.TargetPlayerId).ToList().ForEach(v => v.UnsetVote());

                        nPlayer = GetInfo<NetworkedPlayerInfo>(reader);
                        HudManager.Instance.KillOverlay.ShowKillAnimation(nPlayer, cameFrom.Player.Data);
                        break;
                    case CustomRPCs.ChangeChar:
                        type = GetInfo<Type>(reader);
                        var preserve = GetInfo<bool>(reader);
                        cameFrom.Char = type.ToRole(cameFrom);
                        int id;
                        if (preserve)
                        {
                            cameFrom.Is.Add(cameFrom.Char);
                            for (int i = PlayerControl.AllPlayerControls.Count; ; i++)
                                if (!PlayerManager.Roles.ContainsKey(i))
                                {
                                    id = i;
                                    break;
                                }
                        }
                        else
                        {
                            id = cameFrom.Is[0].Id;
                            foreach (var ability in cameFrom.Is) PlayerManager.Roles.Remove(ability.Id);
                            cameFrom.Is = [cameFrom.Char];
                        }
                        cameFrom.Char.Id = id;
                        PlayerManager.Roles[id] = cameFrom.Char;
                        System.Console.WriteLine($"Registered role {type.Name()} with ID {id}");
                        if (cameFrom.Player == PlayerControl.LocalPlayer) cameFrom.Player.SetTaskText();
                        break;
                    case CustomRPCs.ChangeTeam:
                        cameFrom.Player.Data.Role.TeamType = cameFrom.IsCrewmate ? RoleTeamTypes.Impostor : RoleTeamTypes.Crewmate;
                        RoleManager.Instance.SetRole(cameFrom.Player, cameFrom.IsCrewmate ? RoleTypes.Crewmate : RoleTypes.Impostor);
                        break;
                    case CustomRPCs.EndGame:
                        Coroutines.Start(EndGame(GetInfo<bool>(reader), false));
                        break;

                    case CustomRPCs.WasherTasks:
                        var isDrunk = GetInfo<bool>(reader);
                        var doneTask = GetInfo<TaskTypes>(reader);
                        Washerwoman washer = (Washerwoman)roleFrom;
                        if (isDrunk) washer.DrunkTasks++;
                        washer.Tasks.Add(doneTask);
                        break;
                    case CustomRPCs.Protect:
                        ((Monk)roleFrom).Protected = GetInfo<BOTCPlayer>(reader);
                        break;
                    case CustomRPCs.RavenKill:
                        ((Ravenkeeper)roleFrom).Murderer = GetInfo<byte>(reader);
                        break;
                    case CustomRPCs.VirginKill:
                        nPlayer = GetInfo<NetworkedPlayerInfo>(reader);
                        HudManager.Instance.Chat.AddChat(PlayerControl.LocalPlayer, nPlayer.PlayerName + " voted for " + cameFrom.Player.Data.PlayerName + " and died as a result!", false);
                        break;
                    case CustomRPCs.Shield:
                        ((Soldier)roleFrom).active = GetInfo<bool>(reader);
                        break;
                    case CustomRPCs.ButlerMaster:
                        ((Butler)roleFrom).TrueMaster = GetInfo<byte>(reader);
                        break;
                    case CustomRPCs.Poison:
                        bPlayer = GetInfo<BOTCPlayer>(reader);
                        if (bPlayer == null) ((Poisoner)roleFrom).poisoned.Drinks--;
                        else bPlayer.Drinks++;
                        ((Poisoner)roleFrom).poisoned = bPlayer;
                        break;
                    case CustomRPCs.ScarletUsed:
                        ((ScarletWoman)roleFrom).used = true;
                        break;

                    /*case CustomRPCs.Juggling:
                        ((Juggler)roleFrom).Used = true;
                        break;

                    case CustomRPCs.LunaticLoad:
                        Lunatic lunatic = (Lunatic)roleFrom;
                        type = GetInfo<Type>(reader);
                        lunatic.IThink = type.ToRole(cameFrom);
                        lunatic.SetOwner(cameFrom);
                        System.Console.WriteLine($"Lunatic thinks they are: {lunatic.IThink.Name}");
                        break;
                    case CustomRPCs.Zombify:
                        Zombuul zombuul = (Zombuul)roleFrom;
                        if (PlayerControl.LocalPlayer == zombuul.Zombie.Player)
                        {
                            HudManager.Instance.ReportButton.gameObject.SetActive(true);
                            Minigame.Instance.GetComponent<EmergencyMinigame>().ButtonActive = true;
                        }
                        zombuul.Zombie = GetInfo<BOTCPlayer>(reader);
                        if (PlayerControl.LocalPlayer.Data.IsDead || !PlayerControl.LocalPlayer.Get().IsCrewmate)
                        {
                            zombuul.Zombie.Player.Data.IsDead = false;
                            // TODO: zombie sprite
                        }
                        else zombuul.Zombie.Player.gameObject.SetActive(false);
                        break;

                    case CustomRPCs.MonstaPass:
                        bPlayer = GetInfo<BOTCPlayer>(reader);
                        LilMonsta.Holder = bPlayer;
                        if (bPlayer.Player == PlayerControl.LocalPlayer) bPlayer.MaxCooldown /= 2f;
                        break;*/
                }
            }
        }

        public static void Rpc(this Role origin, params object[] data)
        {
            var writer = AmongUsClient.Instance.StartRpcImmediately(PlayerControl.LocalPlayer.NetId,
                        (byte)CustomRPCs.SendRpc, SendOption.Reliable, -1);

            if (data[0] is not CustomRPCs) throw new ArgumentException($"first parameter must be a {typeof(CustomRPCs).FullName}");
            else System.Console.WriteLine($"RPC: {data[0]}");

            writer.Write((byte)(CustomRPCs)data[0]);
            writer.Write(origin.Id);

            if (data.Length == 1)
            {
                AmongUsClient.Instance.FinishRpcImmediately(writer);
                return;
            }

            foreach (var item in data[1..])
            {

                if (item is bool boolean)
                {
                    writer.Write(boolean);
                }
                else if (item is int integer)
                {
                    writer.Write(integer);
                }
                else if (item is uint uinteger)
                {
                    writer.Write(uinteger);
                }
                else if (item is float Float)
                {
                    writer.Write(Float);
                }
                else if (item is byte Byte)
                {
                    writer.Write(Byte);
                }
                else if (item is sbyte sByte)
                {
                    writer.Write(sByte);
                }
                else if (item is string str)
                {
                    writer.Write(str);
                }
                else if (item is byte[] array)
                {
                    writer.Write(array.Length);
                    foreach (var val in array)
                    {
                        writer.Write(val);
                    }
                }
                else if (item is IEnumerable<byte> list)
                {
                    writer.Write(list.Count());
                    foreach (var val in list)
                    {
                        writer.Write(val);
                    }
                }
                else if (item is Dictionary<IComparable, IComparable> dict)
                {
                    writer.Write(dict.Count);
                    foreach (var key in dict.Keys) writer.Write((byte)key);
                    writer.Write(dict.Count);
                    foreach (var val in dict.Values) writer.Write((byte)val);
                }
                else if (item is Type type && RoleStuff.AllRoles.Contains(type))
                {
                    writer.Write(RoleStuff.AllRoles.IndexOf(type));
                }
                else if (item is Role role)
                {
                    writer.Write(role.Id);
                }
                else if (item is PlayerControl p)
                {
                    writer.Write(p.PlayerId);
                }
                else if (item is BOTCPlayer botc)
                {
                    writer.Write(botc.Player.PlayerId);
                }
                else if (item is PlayerVoteArea va)
                {
                    writer.Write(va.TargetPlayerId);
                }
                else if (item == null)
                {
                    writer.Write(byte.MaxValue);
                }
                else
                {
                    System.Console.WriteLine($"Unknown RPC parameter type: {item.GetType().FullName}");
                }
            }
            AmongUsClient.Instance.FinishRpcImmediately(writer);
        }

        [HarmonyPatch(typeof(RoleManager), nameof(RoleManager.SelectRoles))]
        public static class SetRoles
        {
            public static void Postfix()
            {
                if (!AmongUsClient.Instance.AmHost) return;

                PlayerManager.Players.Clear();
                PlayerManager.Roles.Clear();
                PlayerManager.InMeeting = false;
                Role.KillDistance = LegacyGameOptions.KillDistances[GameOptionsManager.Instance.currentNormalGameOptions.GetInt(Int32OptionNames.KillDistance)];

                foreach (var player in PlayerControl.AllPlayerControls) PlayerManager.Register(player);
                PlayerManager.Players[0].Char.Rpc(CustomRPCs.Register);

                var imposters = PlayerManager.Players.Values.Where(o => !o.IsCrewmate);
                var crewmates = PlayerManager.Players.Values.Where(o => o.IsCrewmate).ToList();
                int playerCount = PlayerManager.Players.Count;

                float outsiderCount = AllOptions.OutsiderCount.Get();

                // Assign Demons
                for (var i = 0; i < AllOptions.MaxDemons.Get(); i++)
                {
                    if (PlayerManager.ActiveRoles.Where(r => RoleStuff.RoleTypeMap[r] == CharTypes.Demon).Any())
                    {
                        var demon = PlayerManager.PickRole(Randy.List(imposters), CharTypes.Demon);
                        demon.bluff = null;
                        /*if (demon.CanDo<FangGu>().Any() && !demon.IsDrunk())
                            outsiderCount += 1;
                        if (demon.CanDo<Vigormortis>().Any() && !demon.IsDrunk())
                            outsiderCount -= 1;*/
                    }
                }

                // Assign Minions with the leftovers
                foreach (var player in imposters)
                {
                    if (player.Char is not Imposter) continue;
                    var playerChar = PlayerManager.PickRole(player, CharTypes.Minion);
                    playerChar.bluff = null;
                    if (playerChar.Char is Baron && !playerChar.IsDrunk())
                        outsiderCount += (int)AllOptions.BaronOutsiders.Get();
                }

                // Assign Outsiders
                outsiderCount = Mathf.Min(outsiderCount, PlayerManager.ActiveRoles.Where(p => RoleStuff.RoleTypeMap[p] == CharTypes.Outsider).ToList().Count);

                var crewRoles = PlayerManager.ActiveRoles.Where(x => x.Alignment()).Count();

                for (int i = 0; i < outsiderCount; i++)
                {
                    var outsider = Randy.List(crewmates);
                    PlayerManager.PickRole(outsider, CharTypes.Outsider);
                    //if (outsider.Char is Hermit) outsiderCount--;
                    crewmates.Remove(outsider);
                    crewRoles--;
                    if (!crewmates.Any() || crewRoles <= PlayerManager.Find(false).Count) break;
                }

                // Assign Townsfolk
                foreach (var player in crewmates)
                {
                    if (crewRoles <= PlayerManager.Find(false).Count) PlayerManager.PickRole(player, CharTypes.Crewmate);
                    else PlayerManager.PickRole(player, CharTypes.Townsfolk);
                    crewRoles--;
                }

                var roles = PlayerManager.Roles.Select(r => (byte)RoleStuff.AllRoles.IndexOf(r.GetType()));
                var players = PlayerManager.Roles.Select(r => r.Value.Owner.Player.PlayerId);


                foreach (var drunk in PlayerManager.Find(typeof(Drunk)))
                {
                    var drunkRole = PlayerManager.ActiveRoles.Where(r => RoleStuff.RoleTypeMap[r] == CharTypes.Townsfolk && !PlayerManager.Find(r).Any());
                    drunk.ChangeChar(Randy.List(drunkRole), true);
                }
                //foreach (var lunatic in PlayerManager.Find<Lunatic>()) lunatic.Load();
                //foreach (var evilTwin in PlayerManager.Find<EvilTwin>()) evilTwin.Load();

                foreach (var imposter in imposters)
                {
                    var bluffs = new List<Type>();
                    foreach (var role in PlayerManager.ActiveRoles)
                    {
                        if (role.Alignment() && !PlayerManager.Find(role).Any())
                        {
                            var activeBluffs = PlayerManager.Players.Values.Select(p => p.bluff);
                            if (!activeBluffs.Contains(role)) bluffs.Add(role);
                        }
                    }
                    if (imposter.Player == PlayerControl.LocalPlayer && !bluffs.Any())
                    {
                        HudManager.Instance.Chat.AddChat(PlayerControl.LocalPlayer, "No bluffs available, you can bluff as Crewmate", false);
                        continue;
                    }
                    imposter.bluff = Randy.List(bluffs);
                    if (imposter.Player == PlayerControl.LocalPlayer) HudManager.Instance.Chat.AddChat(imposter.Player, $"You can bluff as: {imposter.bluff.Name()}", false);
                    else imposter.Char.Rpc(CustomRPCs.GiveBluff, imposter.bluff);
                }
            }
        }

        public static void GetIntro(IntroCutscene __instance)
        {
            var player = PlayerControl.LocalPlayer.Get();
            if (player != null)
            {
                var color = player.IsCrewmate.ToColor();
                __instance.RoleText.text = player.Char.Name;
                __instance.RoleText.color = color;
                __instance.YouAreText.color = color;
                __instance.RoleBlurbText.color = color;
                __instance.RoleBlurbText.text = player.Char.ImposterText;
            }
        }

        public static class IntroCutScenePatch
        {

            [HarmonyPatch(typeof(IntroCutscene._ShowTeam_d__38), nameof(IntroCutscene._ShowTeam_d__38.MoveNext))]
            public static class IntroCutscene_ShowTeam__d_MoveNext
            {
                public static void Postfix(IntroCutscene._ShowRole_d__41 __instance)
                {
                    GetIntro(__instance.__4__this);
                }
            }

            [HarmonyPatch(typeof(IntroCutscene._ShowRole_d__41), nameof(IntroCutscene._ShowRole_d__41.MoveNext))]
            public static class IntroCutscene_ShowRole_d__24
            {
                public static void Postfix(IntroCutscene._ShowRole_d__41 __instance)
                {
                    GetIntro(__instance.__4__this);
                }
            }

            [HarmonyPatch(typeof(IntroCutscene._CoBegin_d__35), nameof(IntroCutscene._CoBegin_d__35.MoveNext))]
            public static class IntroCutscene_CoBegin_d__29
            {
                public static void Postfix(IntroCutscene._CoBegin_d__35 __instance)
                {
                    GetIntro(__instance.__4__this);
                }
            }
        }

        [HarmonyPatch(typeof(GameManager), nameof(GameManager.EndGame))]
        public static class MakeWinners
        {
            public static bool Prefix()
            {
                if (!AmongUsClient.Instance.AmHost) return true;
                if (PlayerManager.Players.Count < PlayerControl.AllPlayerControls.Count) return true;

                /*PlayerManager.Find<Goon>().Where(g => g.Owner.IsCrewmate != g.Alignment).ToList().ForEach(g => g.Owner.ChangeTeam());

                PlayerManager.Find<Ogre>().Where(o => o.Owner.IsCrewmate != o.Friend.IsCrewmate).ToList().ForEach(o => o.Owner.ChangeTeam());

                if (PlayerManager.Find<Heretic>().Count % 2 == 1)
                {
                    PlayerManager.Players.Values.ToList().ForEach(p => p.ChangeTeam());
                }*/
                return true;
            }
        }
    
        public static string CToString(this Color color, string between)
        {
            return $"<color=#{Mathf.RoundToInt(color.r * 255):X2}{Mathf.RoundToInt(color.g * 255):X2}{Mathf.RoundToInt(color.b * 255):X2}>" + between + "</color>";
        }
    }
}
