using BOTCMod.Enums;

namespace BOTCMod.Characters
{
    internal class Juggler : Role
    {
        public bool Used { get; set; }

        public Juggler() : base()
        {
            ImposterText = "Juggle Your Life Away";
            TaskText = "Learn how many imposters ended in your room";
            Used = false;
        }

        public override void MeetingStart()
        {
            if (Used) return;
            SystemTypes roomName = SystemTypes.Doors;
            PlainShipRoom room = null;
            foreach (var r in ShipStatus.Instance.FastRooms)
            {
                if (r.Value.roomArea && r.Value.roomArea.OverlapPoint(PlayerControl.LocalPlayer.GetTruePosition()))
                {
                    room = r.Value;
                    roomName = r.Key;
                    break;
                }
            }
            int imposters = 0;
            foreach (var p in PlayerManager.Players.Values)
            {
                if (!p.IsCrewmate && room.roomArea.OverlapPoint(p.Player.GetTruePosition()))
                {
                    imposters++;
                }
            }
            HudManager.Instance.Chat.AddChat(PlayerControl.LocalPlayer, $"There were {imposters} evil players in {roomName} with you.");
            Used = true;
            //this.Rpc(CustomRPCs.Juggling);
            return;
        }
    }
}
