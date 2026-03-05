using BOTCMod.Enums;
using Reactor.Localization.Utilities;
using Reactor.Utilities;
using System;
using System.Collections.Generic;

namespace BOTCMod.CustomOptions
{
    public class CustomOption
    {
        public static List<CustomOption> AllOptions = new List<CustomOption>();
        public readonly int ID;
        public readonly OptionMenu Menu;

        public Func<object, string> Format;
        public string Name;

        public StringNames StringName;

        protected internal CustomOption(int id, OptionMenu menu, string name, CustomOptionType type, object defaultValue,
            Func<object, string> format = null)
        {
            ID = id;
            Menu = menu;
            Name = name;
            Type = type;
            DefaultValue = Value = defaultValue;
            Format = format ?? (obj => $"{obj}");
            AllOptions.Add(this);
            Set(Value);
            StringName = CustomStringName.CreateAndRegister(name);
        }

        protected internal object Value { get; set; }
        protected internal OptionBehaviour Setting { get; set; }
        protected internal CustomOptionType Type { get; set; }
        public object DefaultValue { get; set; }

        public override string ToString()
        {
            return Format(Value);
        }

        public virtual void OptionCreated()
        {
            Setting.name = Setting.gameObject.name = Name;
        }

        protected internal void Set(object value, bool SendRpc = true, bool Notify = false)
        {
            System.Console.WriteLine($"{Name} set to {value}");

            Value = value;

            if (Setting != null && AmongUsClient.Instance.AmHost && SendRpc) Coroutines.Start(Rpc.SendRpc(this));

            try
            {
                if (Setting is ToggleOption toggle)
                {
                    var newValue = (bool)Value;
                    toggle.oldValue = newValue;
                    if (toggle.CheckMark != null) toggle.CheckMark.enabled = newValue;
                }
                else if (Setting is NumberOption number)
                {
                    var newValue = (float)Value;

                    number.Value = number.oldValue = newValue;
                    number.ValueText.text = ToString();
                }
                else if (Setting is StringOption str)
                {
                    var newValue = (int)Value;

                    str.Value = str.oldValue = newValue;
                    str.ValueText.text = ToString();
                }
            }
            catch
            {
            }

            if (HudManager.InstanceExists && Type != CustomOptionType.Header && Notify)
            {
                HudManager.Instance.Notifier.
                    AddSettingsChangeMessage(StringName, ToString(), HudManager.Instance.Notifier.lastMessageKey != (int)StringName);
            }
        }
    }
}
