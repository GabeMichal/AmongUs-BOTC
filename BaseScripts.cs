using BOTCMod.TroubleBrewing;
using System;
using System.Collections.Generic;

namespace BOTCMod
{
    internal class BaseScripts
    {
        public static List<Type> TroubleBrewing = [
            typeof(Washerwoman),
            typeof(Librarian),
            typeof(Investigator),
            typeof(Chef),
            typeof(Empath),
            typeof(FortuneTeller),
            typeof(Undertaker),
            typeof(Monk),
            typeof(Ravenkeeper),
            typeof(Virgin),
            typeof(Slayer),
            typeof(Soldier),
            typeof(Mayor),

            typeof(Butler),
            typeof(Saint),
            typeof(Recluse),
            typeof(Drunk),

            typeof(Poisoner),
            typeof(Spy),
            typeof(Baron),
            typeof(ScarletWoman),

            typeof(Imp),
            ];

        public static List<Type> Unimplemented = [
            /*typeof(Lunatic), // Literally everything
            typeof(Philosopher), // Selecting a role
            typeof(Cerenovus), // Selecting madness
            typeof(EvilTwin), // What to do if EvilTwin is good
            typeof(Lycanthrope), // Kill Rpc for resetting cooldown
            typeof(Goblin), // Button graphic for goblin + animations for claiming goblin
            typeof(OrganGrinder), // Rpcs for marking who voted when organ grinder is active
            typeof(Vigormortis), // Rpc for vigor ablitity
            typeof(Mutant), // Rpc for failed madness
            typeof(Sailor), // Rpc for drunk/undrunk
            typeof(SnakeCharmer), // Rpc for character swap
            typeof(LilMonsta), // Setting for monsta cooldown mult + rpc for monsta swap
            typeof(Ravenkeeper), // Animation for swarming ravens
            typeof(RoleButton), // Just generally need graphics for these
            typeof(FangGu), // Impossible case where two outsider fang gus kill each other? idk
            typeof(Hatter), // What happens when the hatter's button is pressed*/

            ];
    }
}
