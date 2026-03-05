using BOTCMod.CustomOptions;
using BOTCMod.Enums;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BOTCMod.TroubleBrewing
{
    internal class Empath : Role
    {
        public Dictionary<byte, float> EmpathInfo { get; set; }
        public Dictionary<byte, bool> EmpathShown { get; set; }
        public List<byte> NearbyPlayers { get; set; }
        public float Timer { get; set; }

        public Empath() : base()
        {
            EmpathInfo = [];
            EmpathShown = [];
            NearbyPlayers = [];
            Timer = AllOptions.EmpathTime.Get();
            ImposterText = "Read The Alignments Of Nearby Players";
            TaskText = "Stay near 1 or 2 suspicious players to find how many are evil";
        }

        public override void AbilityHUD(HudManager __instance)
        {
            NearbyPlayers = [.. PlayerManager.Players.Values.Where(p => p.Player != PlayerControl.LocalPlayer && !p.Player.Data.IsDead && Vector2.Distance(PlayerControl.LocalPlayer.GetTruePosition(), p.Player.GetTruePosition()) < AllOptions.EmpathRange.Get()).Select(p => p.Player.PlayerId)];
            if (NearbyPlayers.Count < 3)
            {
                foreach (var player in NearbyPlayers)
                {
                    if (!EmpathInfo.ContainsKey(player)) EmpathInfo[player] = 0f;
                    EmpathInfo[player] += Time.deltaTime;
                }
                if (NearbyPlayers.Count == NearbyPlayers.Where(p => EmpathInfo[p] > Timer).Count())
                {
                    int evilCount = (int)GetInfo(NearbyPlayers);
                    if (evilCount == 0) foreach (var player in NearbyPlayers) EmpathShown[player] = true;
                    else if (evilCount == NearbyPlayers.Count) foreach (var player in NearbyPlayers) EmpathShown[player] = false;
                    else
                    {
                        var evil = Randy.Rand.Next(1);
                        EmpathShown[NearbyPlayers[evil]] = false;
                        EmpathShown[NearbyPlayers[1 - evil]] = true;
                    }
                }
            }

            foreach (var player in PlayerManager.Players.Values.Select(p => p.Player.PlayerId).Except(NearbyPlayers))
                if (EmpathInfo.ContainsKey(player))
                    EmpathInfo[player] = Mathf.Max(EmpathInfo[player] - Time.deltaTime, 0f);
        }

        public override object GetTrueInfo(object param = null)
        {
            List<byte> players = (List<byte>)param;
            return players.Where(p => !p.Get().IsCrewmate).Count();
        }

        public override object GetFalseInfo(object param = null)
        {
            List<byte> players = (List<byte>)param;
            if (players.Count == 1) return players[0].Get().IsCrewmate ? 1 : 0;
            List<int> ints = [0, 1, 2];
            ints.Remove(players.Where(p => !p.Get().IsCrewmate).Count());
            return Randy.List(ints);
        }

        public override void MeetingEnd()
        {
            EmpathInfo.Clear();
            EmpathShown.Clear();
        }
    }
}
