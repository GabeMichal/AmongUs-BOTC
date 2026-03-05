using BOTCMod.Enums;

namespace BOTCMod.CustomOptions
{
    internal class CustomHeaderOption : CustomOption
    {
        protected internal CustomHeaderOption(int id, OptionMenu menu, string name) : base(id, menu, name, CustomOptionType.Header, 0)
        {
        }

        public override void OptionCreated()
        {
            base.OptionCreated();
            Setting.Cast<ToggleOption>().TitleText.text = Name;
        }
    }
}
