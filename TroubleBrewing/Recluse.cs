using BOTCMod.Enums;

namespace BOTCMod.TroubleBrewing
{
    internal class Recluse : Role
    {
        public Recluse() : base() 
        {
            ImposterText = "Stay Away From Crewmates";
            TaskText = "Nearby crewmates will be poisoned by your presence";
        }
    }
}
