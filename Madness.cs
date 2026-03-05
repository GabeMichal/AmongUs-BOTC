using System;
using System.Collections.Generic;
using System.Linq;

namespace BOTCMod
{
    internal class Madness(int index, object parameter, float limit)
    {
        public static List<Func<float, string>> Rules =
        [
            x => $"Complete {x} tasks",
            x => $"Stay in {(SystemTypes)x}",
            x => "Remain unseen for most of the round",
            x => "Do not complete any tasks",
            x => "Don't access any terminals (admin, cams, etc)",
            x => "Don't use any role buttons",
            x => $"Use your role's button at least {x} times",
            x => $"Stay near {((byte) x).GetPlayer().PlayerName} for most of the round",
            x => "Remain moving for most of the round",
            x => $"Stand on top of a vent for {x} seconds",
            x => "Don't fix any sabotages",
            x => $"Fix {x} sabotages",
            x => "Don't report a body",
            ];

        public object Parameter = parameter;
        public int Index = index;
        public float Limit = limit;
        public float Value = 0;

        public string GetString()
        {
            if (Index < 0 || Index >= Rules.Count) return "Error! No rule selected";
            float value;
            if (Parameter is PlainShipRoom pr) value = (byte)pr.RoomId;
            else if (Parameter is PlayerControl pc) value = pc.PlayerId;
            else value = Limit;
            return "Madness Rule! " + Rules[Index](value);
        }

        public bool Passed()
        {
            if (Check()) return true;
            var livingPlayers = PlayerManager.Players.Values.Where(p => !p.Player.Data.IsDead).ToList();
            var livingImps = livingPlayers.Where(p => !p.IsCrewmate).ToList();
            if (livingImps.Count * 2 + 1 == livingPlayers.Count)
            {
                for (int i = -2; i <= 2; i++)
                {
                    var newRule = new Madness(Index, Parameter, Limit) { Value = Value + i };
                    if (newRule.Check())
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public bool Check()
        {
            return Index switch
            {
                0 or 1 or 6 or 7 or 9 or 11 => Value >= (float)Parameter,
                3 or 4 or 5 or 10 or 12 => Value == 0,
                2 or 8 => Value <= (float)Parameter,
                _ => true,
            };
        }

        public static HashSet<ImageNames> Terminals = [ImageNames.CamsButton, ImageNames.AdminMapButton, ImageNames.MIRAAdminButton, ImageNames.PolusAdminButton, ImageNames.DoorLogsButton, ImageNames.VitalsButton, ImageNames.AirshipAdminButton];

        public static List<Madness> ActiveRules { get; set; } = [];
    }
}
