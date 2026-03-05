using Reactor.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace BOTCMod.TroubleBrewing
{
    internal class Slayer : Role
    {
        public bool used { get; set; }
        public Dictionary<byte, GameObject> Buttons { get; set; }

        public Slayer() : base()
        {
            used = false;
            Buttons = [];
            ImposterText = "Take Matters Into Your Own Hands";
            TaskText = "Shoot a player during the meeting to kill an imposter";
        }

        public override void MeetingStart()
        {
            if (used) return;

            foreach (var voteArea in MeetingHud.Instance.playerStates)
            {
                var player = voteArea.TargetPlayerId.Get();
                if (player == null || player.Player.Data.IsDead || player.Player.Data.Disconnected || Buttons.ContainsKey(voteArea.TargetPlayerId))
                    continue;

                var button = voteArea.Buttons.transform.GetChild(0).gameObject;
                var parent = button.transform.parent.parent;

                var shoot = UnityEngine.Object.Instantiate(button, voteArea.transform);
                var renderer = shoot.GetComponent<SpriteRenderer>();
                renderer.sprite = BOTCModPlugin.SlayerShot;
                shoot.transform.localPosition = new Vector3(-0.35f, 0f, -2f);
                shoot.transform.localScale = new Vector3(0.07f, 0.07f, 0.07f);
                shoot.layer = 5;
                shoot.transform.parent = parent;

                var buttonEvent = new Button.ButtonClickedEvent();
                buttonEvent.AddListener(MurderImp(player));
                shoot.GetComponent<PassiveButton>().OnClick = buttonEvent;

                var collider = shoot.GetComponent<BoxCollider2D>();
                collider.size = renderer.sprite.bounds.size;
                collider.offset = Vector2.zero;

                shoot.transform.GetChild(0).gameObject.Destroy();

                Buttons[voteArea.TargetPlayerId] = shoot;
            }
        }

        public static Action MurderImp(BOTCPlayer player)
        {
            void Listener()
            {
                //foreach (var slayer in PlayerControl.LocalPlayer.CanDo<Slayer>())
                if (PlayerControl.LocalPlayer.Get()?.Char is Slayer slayer)
                {
                    if (slayer.used) return;
                        
                    if (!slayer.IsDrunk() && (!player.IsCrewmate /*|| PlayerManager.Find<Lleech>().Where(l => l.Host == player).Any()*/))
                    {
                        //if (!player.CanDo<Lleech>().Any())
                        {
                            player.Player.PlayerId.GetVoter()?.MeetingDie(PlayerControl.LocalPlayer);
                        }
                    }
                    slayer.used = true;
                    foreach (var button in slayer.Buttons)
                    {
                        button.Value.SetActive(false);
                        button.Value.GetComponent<PassiveButton>().OnClick = new Button.ButtonClickedEvent();
                    }
                    slayer.Buttons.Clear();
                    return;
                }
                throw new ArgumentException("Slayer shot when they weren't supposed to!");
            }
            return Listener;
        }
    }
}
