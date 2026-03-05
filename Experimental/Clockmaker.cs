using HarmonyLib;
using Microsoft.VisualBasic;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using UnityEngine;

namespace BOTCMod.Characters
{
    internal class Clockmaker : Role
    {
        public Dictionary<BOTCPlayer, Dictionary<BOTCPlayer, float>> ImpTimes { get; set; }
        public float RoundTime { get; set; }

        public Clockmaker() : base()
        {
            ImpTimes = [];
            RoundTime = 0; // TODO: replace with a setting limit
        }

        public override void AbilityHUD(HudManager __instance)
        {
            foreach (var p in PlayerManager.Players.Values.Where(p => !p.IsCrewmate))
            {
                foreach (var p2 in PlayerManager.Players.Values)
                {
                    if (p2 == p) continue;
                    if (Vector2.Distance(p.Player.GetTruePosition(), p2.Player.GetTruePosition()) > 2f) continue; // TODO: setting?
                    if (!ImpTimes.ContainsKey(p)) ImpTimes[p] = [];
                    if (!ImpTimes[p].ContainsKey(p2)) ImpTimes[p][p2] = 0;
                    ImpTimes[p][p2] += Time.deltaTime;
                }
            }
            RoundTime += Time.deltaTime;
        }

        public override void MeetingStart()
        {
            HudManager.Instance.Chat.AddChat(Owner.Player, (int)GetInfo() + " players were near an imposter this round.");
        }

        public override void MeetingEnd()
        {
            RoundTime = 0;
            ImpTimes = [];
        }

        public override object GetTrueInfo(object param = null)
        {
            List<int> result = [];
            foreach (var player in ImpTimes)
            {
                result.Add(player.Value.Values.Count(p => p >= RoundTime/2)); // TODO: setting?
            }
            return result.Max();
        }

        public override object GetFalseInfo(object param = null)
        {
            var t = (int)GetTrueInfo(param);
            if (t == 0) return 1;
            else if (t == 1) return 0;
            else return t - 2;
        }
    }
}
