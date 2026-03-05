using System;
using System.Collections.Generic;
using System.Linq;

namespace BOTCMod
{
    internal class Randy
    {
        public static Random Rand = new();

        public static T List<T>(IEnumerable<T> list)
        {
            if (!list.Any()) return default;
            return list.ElementAt(Rand.Next(list.Count()));
        }
    }
}
