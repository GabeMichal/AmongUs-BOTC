using HarmonyLib;
using Reactor.Utilities;
using Reactor.Utilities.Extensions;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace BOTCMod.Characters
{
    internal class Goblin : Role
    {
        public bool Active { get; set; }
        public bool Used { get; set; }
        public GameObject GButton { get; set; }

        public Goblin() : base()
        {
            Active = true;
            Used = false;
            GButton = null;
        }

        public override void MeetingStart()
        {
            if (GButton != null) return;

            var voteArea = Owner.Player.PlayerId.GetVoter();

            var button = voteArea.Buttons.transform.GetChild(0).gameObject;
            var parent = button.transform.parent.parent;

            var claim = UnityEngine.Object.Instantiate(button, voteArea.transform);
            var renderer = claim.GetComponent<SpriteRenderer>();
            renderer.sprite = BOTCModPlugin.SlayerShot; // TODO: Replace with goblin sprite
            claim.transform.localPosition = new Vector3(-0.35f, 0f, -2f);
            claim.transform.localScale = new Vector3(0.07f, 0.07f, 0.07f);
            claim.layer = 5;
            claim.transform.parent = parent;

            var buttonEvent = new Button.ButtonClickedEvent();
            buttonEvent.AddListener(ClaimGoblin());
            claim.GetComponent<PassiveButton>().OnClick = buttonEvent;

            var collider = claim.GetComponent<BoxCollider2D>();
            collider.size = renderer.sprite.bounds.size;
            collider.offset = Vector2.zero;

            claim.transform.GetChild(0).gameObject.Destroy();

            GButton = claim;
        }

        public static Action ClaimGoblin()
        {
            void Listener()
            {
                HudManager.Instance.Chat.freeChatField.textArea.text = "I am the Goblin!";
                HudManager.Instance.Chat.SendChat();
            }
            return Listener;
        }

        [HarmonyPatch(typeof(ExileController), nameof(ExileController.BeginForGameplay))]
        public class GoblinWin
        {
            public static void Postfix(ExileController __instance)
            {
                if (!AmongUsClient.Instance.AmHost) return;
                var exiled = __instance.initData.networkedPlayer;
                if (exiled == null) return;
                var player = exiled.Object.Get();
                if (player != null && player.CanDo<Goblin>().Where(g => g.Active).Any())
                {
                    if (PlayerControl.AllPlayerControls.ToArray().Where(p => !p.Data.IsDead).Count() == 3) return;
                    Coroutines.Start(Utils.EndGame(player.IsCrewmate, true));
                    //Utils.Rpc(CustomRPCs.GoblinWin, player.Alignment);
                }
            }
        }

        [HarmonyPatch(typeof(ChatController), nameof(ChatController.AddChat))]
        public class GoblinAnim
        {
            public static void Postfix(PlayerControl sourcePlayer, string chatText)
            {
                if (chatText == "I am the Goblin!")
                {
                    var voteArea = sourcePlayer.PlayerId.GetVoter();
                    if (sourcePlayer.Think<Goblin>().Where(g => !g.Used).Any())
                    {
                        foreach (var goblin in sourcePlayer.Think<Goblin>())
                        {
                            goblin.GButton.SetActive(false);
                            goblin.GButton.GetComponent<PassiveButton>().OnClick = new Button.ButtonClickedEvent();

                            if (goblin.Used) continue;
                            goblin.Used = true;

                            if (goblin.IsDrunk()) break;
                            foreach (var player in MeetingHud.Instance.playerStates) if (player.DidVote && player.VotedFor == goblin.Owner.Player.PlayerId) break;

                            goblin.Active = true;
                        }
                    }
                    // TODO: Goblin animations
                }
            }
        }
    }
}
