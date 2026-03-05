using BOTCMod.Enums;
using BOTCMod.TroubleBrewing;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BOTCMod
{
    internal static class RoleStuff
    {
        public static List<Type> AllRoles = [
            // Trouble Brewing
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
            
            // Sects and Violets
            /*typeof(Dreamer),
            typeof(SnakeCharmer),
            typeof(Savant),
            typeof(Philosopher),
            typeof(Juggler),
            typeof(Sage),

            typeof(Mutant),
            typeof(Sweetheart),

            typeof(EvilTwin),
            typeof(Cerenovus),

            typeof(FangGu),
            typeof(Vigormortis),

            // Bad Moon Rising
            typeof(Sailor),
            typeof(TeaLady),
            typeof(Lunatic),
            typeof(Tinker),
            typeof(Assassin),
            typeof(Mastermind),
            typeof(Po),

            // Experimental
            typeof(Alchemist),
            typeof(Cannibal),
            typeof(Lycanthrope),
            typeof(Magician),
            typeof(PoppyGrower),

            typeof(Hatter),
            typeof(Hermit),
            typeof(Heretic),
            typeof(Ogre),
            typeof(Zealot),

            typeof(Boffin),
            typeof(Boomdandy),
            typeof(Fearmonger),
            typeof(Goblin),
            typeof(OrganGrinder),
            typeof(Psychopath),

            typeof(Al_Hadikhia),
            typeof(LilMonsta),
            typeof(Lleech),*/

            // Vanilla
            typeof(Crewmate),
            typeof(Imposter),
            ];

        public static readonly Dictionary<Type, CharTypes> RoleTypeMap = new()
        {
            // Trouble Brewing
            { typeof(Washerwoman), CharTypes.Townsfolk },
            { typeof(Librarian), CharTypes.Townsfolk },
            { typeof(Investigator), CharTypes.Townsfolk },
            { typeof(Chef), CharTypes.Townsfolk },
            { typeof(Empath), CharTypes.Townsfolk },
            { typeof(FortuneTeller), CharTypes.Townsfolk },
            { typeof(Undertaker), CharTypes.Townsfolk },
            { typeof(Monk), CharTypes.Townsfolk },
            { typeof(Ravenkeeper), CharTypes.Townsfolk },
            { typeof(Virgin), CharTypes.Townsfolk },
            { typeof(Slayer), CharTypes.Townsfolk },
            { typeof(Soldier), CharTypes.Townsfolk },
            { typeof(Mayor), CharTypes.Townsfolk },

            { typeof(Butler), CharTypes.Outsider },
            { typeof(Saint), CharTypes.Outsider },
            { typeof(Recluse), CharTypes.Outsider },
            { typeof(Drunk), CharTypes.Outsider },

            { typeof(Poisoner), CharTypes.Minion },
            { typeof(Spy), CharTypes.Minion },
            { typeof(Baron), CharTypes.Minion },
            { typeof(ScarletWoman), CharTypes.Minion },

            { typeof(Imp), CharTypes.Demon },

            // Sects and Violets
            /*{ typeof(Dreamer), CharTypes.Townsfolk },
            { typeof(SnakeCharmer), CharTypes.Townsfolk },
            { typeof(Savant), CharTypes.Townsfolk },
            { typeof(Philosopher), CharTypes.Townsfolk },
            { typeof(Juggler), CharTypes.Townsfolk },
            { typeof(Sage), CharTypes.Townsfolk },

            { typeof(Mutant), CharTypes.Outsider },
            { typeof(Sweetheart), CharTypes.Outsider },

            { typeof(EvilTwin), CharTypes.Minion },
            { typeof(Cerenovus), CharTypes.Minion },

            { typeof(FangGu), CharTypes.Demon },
            { typeof(Vigormortis), CharTypes.Demon },

            // Bad Moon Rising
            { typeof(Sailor), CharTypes.Townsfolk },
            { typeof(TeaLady), CharTypes.Townsfolk },
            { typeof(Lunatic), CharTypes.Outsider },
            { typeof(Tinker), CharTypes.Outsider },
            { typeof(Assassin), CharTypes.Minion },
            { typeof(Mastermind), CharTypes.Minion },
            { typeof(Po), CharTypes.Demon },

            // Experimental
            { typeof(Alchemist), CharTypes.Townsfolk },
            { typeof(Cannibal), CharTypes.Townsfolk },
            { typeof(Lycanthrope), CharTypes.Townsfolk },
            { typeof(Magician), CharTypes.Townsfolk },
            { typeof(PoppyGrower), CharTypes.Townsfolk },

            { typeof(Hatter), CharTypes.Outsider },
            { typeof(Hermit), CharTypes.Outsider },
            { typeof(Heretic), CharTypes.Outsider },
            { typeof(Ogre), CharTypes.Outsider },
            { typeof(Zealot), CharTypes.Outsider },

            { typeof(Boffin), CharTypes.Minion },
            { typeof(Boomdandy), CharTypes.Minion },
            { typeof(Fearmonger), CharTypes.Minion },
            { typeof(Goblin), CharTypes.Minion },
            { typeof(OrganGrinder), CharTypes.Minion },
            { typeof(Psychopath), CharTypes.Minion },

            { typeof(Al_Hadikhia), CharTypes.Demon },
            { typeof(LilMonsta), CharTypes.Demon },
            { typeof(Lleech), CharTypes.Demon },*/

            // Vanilla
            { typeof(Crewmate), CharTypes.Crewmate },
            { typeof(Imposter), CharTypes.Imposter },
        };

        public static Dictionary<CharTypes, Color> ColorTypes = new()
        {
            { CharTypes.Townsfolk, new Color(0.1216f, 0.3961f, 1f) },
            { CharTypes.Outsider, new Color(0.2745f, 0.8353f, 1f) },
            { CharTypes.Minion, new Color(1f, 0.4118f, 0f) },
            { CharTypes.Demon, new Color(0.8078f, 0.0039f, 0f) },
        };

        public static List<Type> DeadRoles =
            [
            typeof(Ravenkeeper),
            typeof(ScarletWoman),

            /*typeof(Sage),
            typeof(Boomdandy),
            
            typeof(Magician),
            typeof(Hatter),*/
            ];

        public static Role ToRole(this Type role, BOTCPlayer owner = null)
        {
            if (owner != null) System.Console.WriteLine("Giving player " + owner.Player.Data.PlayerName + " the role " + role.Name());
            else System.Console.WriteLine("Creating role " + role.Name() + " with no owner");
            Role newRole = (Role)Activator.CreateInstance(role);
            newRole.Owner = owner;
            return newRole;
        }

        public static T ToRole<T>(BOTCPlayer owner = null) where T : Role
        {
            Role newRole = Activator.CreateInstance<T>();
            newRole.Owner = owner;
            return (T)newRole;
        }

        public static string Name(this Type role)
        {
            string name = role.ToString();
            string result = "";
            for (int i = 0; i < name.Length; i++)
            {
                if (char.IsUpper(name[i]) && result != "")
                {
                    result += " ";
                }
                result += name[i];
                if (name[i] == '.') result = "";
            }
            return result;
        }

        public static Color ToColor(this bool alignment)
        {
            return alignment ? ColorTypes[CharTypes.Townsfolk] : ColorTypes[CharTypes.Demon];
        }

        public static bool Alignment(this Type role)
        {
            return RoleTypeMap[role] is CharTypes.Townsfolk or CharTypes.Outsider or CharTypes.Crewmate;
        }

        public static Type GetFalseRole(this BOTCPlayer player, object rule = null)
        {
            if (rule is bool && !(bool)rule) return Randy.List(PlayerManager.ActiveRoles.Where(p => !p.Alignment() && player.Char.GetType() != p));

            if (player.bluff != null && player.bluff != player.Char.GetType())
            {
                return player.bluff;
            }
            if (player.Char is Drunk drunk) return drunk.IThink.GetType();
            //if (player.Char is Lunatic lunatic) return lunatic.IThink.GetType();
            List<Type> drunkRoles = [];
            if (PlayerManager.ActiveRoles.Contains(typeof(Drunk))) drunkRoles.Add(typeof(Drunk));
            //if (PlayerManager.ActiveRoles.Contains(typeof(Lunatic))) drunkRoles.Add(typeof(Lunatic));
            //if (PlayerManager.ActiveRoles.Contains(typeof(Hermit)) && drunkRoles.Count > 0) drunkRoles.Add(typeof(Hermit));
            //if (PlayerManager.ActiveRoles.Contains(typeof(Marionette))) drunkRoles.Add(typeof(Marionette));
            drunkRoles.Remove(player.Char.GetType());
            if (drunkRoles.Any()) return Randy.List(drunkRoles);

            if (rule is bool) return Randy.List(PlayerManager.ActiveRoles.Where(r => r.Alignment() == (bool)rule));
            return Randy.List(PlayerManager.ActiveRoles.Where(p => !p.Alignment()));
        }
    }
}
