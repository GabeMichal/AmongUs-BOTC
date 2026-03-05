using BOTCMod.Enums;
using System;

namespace BOTCMod.CustomOptions
{
    internal class CustomToggleOption : CustomOption
    {
        public Type Role { get; internal set; }

        protected internal CustomToggleOption(int id, OptionMenu menu, string name, bool value = true, Type role = null) : base(id, menu, name,
            CustomOptionType.Toggle,
            value)
        {
            Format = val => (bool)val ? "On" : "Off";
            Role = role;
        }

        protected internal bool Get()
        {
            return (bool)Value;
        }

        protected internal void Toggle()
        {
            Set(!Get());
            if (Menu == OptionMenu.rolelist)
            {
                if (Name == "Trouble Brewing")
                {
                    foreach (var option in AllOptions)
                    {
                        if (option is CustomToggleOption toggle && BaseScripts.TroubleBrewing.Contains(toggle.Role))
                        {
                            option.Set(Get());
                        }
                    }
                }
                else if (BaseScripts.TroubleBrewing.Contains(Role))
                {
                    if (CustomOptions.AllOptions.TroubleBrewingOn.Get()) CustomOptions.AllOptions.TroubleBrewingOn.Set(false);
                }
            }
            if (Name == "Override Outsider Count" && !Get())
            {
                CustomOptions.AllOptions.OutsiderCount.Set((float)((PlayerControl.AllPlayerControls.Count - 1) % 3));
            }
        }

        public override void OptionCreated()
        {
            base.OptionCreated();
            var tgl = Setting.Cast<ToggleOption>();
            tgl.CheckMark.enabled = Get();
        }
    }
}
