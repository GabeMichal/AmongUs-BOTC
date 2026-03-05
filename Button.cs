using System;
using System.Collections.Generic;
using UnityEngine;

namespace BOTCMod
{
    internal class RoleButton(float uses, Sprite sprite, string text, bool canInteract, float range, Role role, float cooldown, Func<BOTCPlayer, bool> avoid, Func<BOTCPlayer, bool> skip, Type targetType)
    {
        public string text { get; set; } = text;
        public float uses { get; set; } = uses;
        public Sprite sprite { get; set; } = sprite;
        public bool canInteract { get; set; } = canInteract;
        public float range { get; set; } = range;
        public Role role { get; set; } = role;
        public float Cooldown { get; set; } = cooldown;
        public float MaxCooldown { get; set; } = cooldown;
        public BOTCPlayer target { get; set; } = null;
        public bool enabled { get; set; } = true;
        public Type targetType = targetType ?? typeof(PlayerControl);
        public AbilityButton instance = null;
        public Func<BOTCPlayer, bool> avoid = avoid;
        public Func<BOTCPlayer, bool> skip = skip;
        public List<Func<BOTCPlayer, bool>> rules = [avoid, skip]; // Format: [avoid, skip]
        public bool ChooseRole = false;
    }
}
