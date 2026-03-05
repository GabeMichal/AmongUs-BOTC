using System.Linq;
using UnityEngine;

namespace BOTCMod.Characters
{
    internal class Cerenovus : Role
    {
        public Madness MadRule { get; set; }
        public byte Target { get; set; }

        public Cerenovus() : base()
        {
            MadRule = null;
            Target = byte.MaxValue;
        }

        // TODO: let cerenovus choose target and rule
    }
}
