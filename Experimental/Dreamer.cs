using BOTCMod.Enums;
using Epic.OnlineServices.Platform;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BOTCMod.Characters
{
    internal class Dreamer : Role
    {
        public Dictionary<byte, float> CloseTime { get; set; }
        public float RoundTime { get; set; }
        public Dictionary<byte, Type> Shown { get; set; }

        public Dreamer() : base()
        {
            CloseTime = [];
            RoundTime = 0;
            Shown = [];
        }

        public override void AbilityHUD(HudManager __instance)
        {
            RoundTime += Time.deltaTime;
            foreach (var player in PlayerManager.Players.Values)
            {
                if (Vector2.Distance(player.Player.GetTruePosition(), Owner.Player.GetTruePosition()) < 2f)
                {
                    if (!PlayerManager.Players.ContainsKey(player.Player.PlayerId)) CloseTime[player.Player.PlayerId] = 0;
                    CloseTime[player.Player.PlayerId] += Time.deltaTime;
                }
            }
        }

        public override object GetTrueInfo(object param = null)
        {
            return ((BOTCPlayer)param).Char.GetType();
        }

        public override object GetFalseInfo(object param = null)
        {
            return ((BOTCPlayer)param).GetFalseRole();
        }

        public override void MeetingStart()
        {
            foreach (var p in CloseTime)
            {
                if (p.Value >= RoundTime * 0.9)
                {
                    Shown[p.Key] = (Type)GetInfo(p.Key.Get());
                }
            }
            RoundTime = 0;
            CloseTime.Clear();
        }
    }
}
