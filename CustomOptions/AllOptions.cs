using BOTCMod.TroubleBrewing;
using BOTCMod.Enums;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace BOTCMod.CustomOptions
{
    internal class AllOptions
    {
        public static CustomHeaderOption ClassicScripts;
        public static CustomToggleOption TroubleBrewingOn;

        public static CustomHeaderOption TroubleBrewing;
        public static CustomHeaderOption Experimental;
        public static List<CustomToggleOption> ActiveRoles;


        public static CustomNumberOption LibrarianTime;
        public static CustomNumberOption LibrarianUp;
        public static CustomToggleOption DrunkInvest;
        public static CustomNumberOption ChefMaxRange;
        public static CustomNumberOption ChefMaxOpacity;
        public static CustomNumberOption EmpathRange;
        public static CustomNumberOption EmpathTime;
        public static CustomNumberOption FortuneMissChance;
        public static CustomNumberOption MonkCD;
        public static CustomNumberOption MonkActiveTime;
        public static CustomNumberOption MonkRange;
        public static CustomNumberOption RavenActive;
        public static CustomNumberOption SoldierCD;
        public static CustomNumberOption SoldierActive;
        public static CustomToggleOption MayorWinsOnVote;
        public static CustomToggleOption MayorWinsOnSkip;
        public static CustomToggleOption MayorWinsOnTie;

        public static CustomToggleOption OverrideOutsiders;
        public static CustomNumberOption OutsiderCount;
        public static CustomNumberOption ButlerCD;
        public static CustomNumberOption RecluseRange;

        public static CustomNumberOption PoisonerCD;
        public static CustomNumberOption PoisonerActive;
        public static CustomToggleOption SpyDoTasks;
        public static CustomNumberOption BaronOutsiders;
        public static CustomNumberOption WomanTransferMax;

        public static CustomNumberOption MaxDemons;
        public static CustomToggleOption ImpWorksOn3;

        public static Func<object, string> PercentFormat { get; } = value => $"{value:0}%";
        private static Func<object, string> CooldownFormat { get; } = value => $"{value:0.0#}s";
        private static Func<object, string> MultiplierFormat { get; } = value => $"{value:0.0#}x";

        public static void GetOptions()
        {
            var num = 0;

            ClassicScripts = new CustomHeaderOption(num++, OptionMenu.rolelist, "Classic Scripts");
            TroubleBrewingOn = new CustomToggleOption(num++, OptionMenu.rolelist, "Trouble Brewing", true);

            ActiveRoles = [];
            foreach (var role in RoleStuff.AllRoles)
            {
                if (role == typeof(Crewmate) || role == typeof(Imposter)) continue;

                bool active = false;
                if (BaseScripts.TroubleBrewing.Contains(role))
                {
                    active = true;
                    TroubleBrewing ??= new CustomHeaderOption(num++, OptionMenu.rolelist, "Trouble Brewing Roles");
                }
                //else if (BaseScripts.SectsNViolets.Contains(role)) SectsNViolets ??= new CustomHeaderOption(num++, OptionMenu.rolelist, "Sects and Violets Roles");
                //else if (BaseScripts.BadMoonRising.Contains(role)) BadMoonRising ??= new CustomHeaderOption(num++, OptionMenu.rolelist, "Bad Moon Rising Roles");
                else Experimental ??= new CustomHeaderOption(num++, OptionMenu.rolelist, "Experimental Roles");

                Color color = RoleStuff.ColorTypes[RoleStuff.RoleTypeMap[role]];
                ActiveRoles.Add(new CustomToggleOption(num++, OptionMenu.rolelist, color.CToString(role.Name()), active, role));
            }

            LibrarianTime = new CustomNumberOption(num++, OptionMenu.townsfolk, "Librarian Admin Time", 10f, 5f, 15f, 1f, CooldownFormat);
            LibrarianUp = new CustomNumberOption(num++, OptionMenu.townsfolk, "Librarian Time Added Per Task", 1f, 0.25f, 2f, 0.25f, CooldownFormat);
            DrunkInvest = new CustomToggleOption(num++, OptionMenu.townsfolk, "Investigator Sees Vents While Drunk", true);
            ChefMaxRange = new CustomNumberOption(num++, OptionMenu.townsfolk, "Chef Max Range", 10f, 1f, 10f, 1f, MultiplierFormat);
            ChefMaxOpacity = new CustomNumberOption(num++, OptionMenu.townsfolk, "Chef Max Opacity", 0.5f, 0.1f, 0.7f, 0.05f, PercentFormat);
            EmpathRange = new CustomNumberOption(num++, OptionMenu.townsfolk, "Empath Range", 2f, 1f, 4f, 0.25f, MultiplierFormat);
            EmpathTime = new CustomNumberOption(num++, OptionMenu.townsfolk, "Empath Time", 20f, 1f, 60f, 5f, CooldownFormat);
            FortuneMissChance = new CustomNumberOption(num++, OptionMenu.townsfolk, "Fortune Teller Herring Chance", 50f, 0f, 100f, 10f, PercentFormat);
            MonkCD = new CustomNumberOption(num++, OptionMenu.townsfolk, "Monk Cooldown", 30f, 10f, 60f, 5f, CooldownFormat);
            MonkActiveTime = new CustomNumberOption(num++, OptionMenu.townsfolk, "Monk Active Time", 10f, 5f, 30f, 5f, CooldownFormat);
            MonkRange = new CustomNumberOption(num++, OptionMenu.townsfolk, "Monk Range", 2f, 1f, 4f, 0.25f, MultiplierFormat);
            RavenActive = new CustomNumberOption(num++, OptionMenu.townsfolk, "Ravenkeeper Active Time", 5f, 1f, 10f, 1f, CooldownFormat);
            SoldierCD = new CustomNumberOption(num++, OptionMenu.townsfolk, "Soldier Cooldown", 15f, 10f, 30f, 5f, CooldownFormat);
            SoldierActive = new CustomNumberOption(num++, OptionMenu.townsfolk, "Soldier Active Time", 5f, 1f, 10f, 1f, CooldownFormat);
            MayorWinsOnVote = new CustomToggleOption(num++, OptionMenu.townsfolk, "Mayor Wins on Vote", false);
            MayorWinsOnSkip = new CustomToggleOption(num++, OptionMenu.townsfolk, "Mayor Wins on Skip", true);
            MayorWinsOnTie = new CustomToggleOption(num++, OptionMenu.townsfolk, "Mayor Wins on Tie", false);

            OverrideOutsiders = new CustomToggleOption(num++, OptionMenu.outsider, "Override Outsider Count", false);
            OutsiderCount = new CustomNumberOption(num++, OptionMenu.outsider, "Outsider Count", 2f, 0f, 4f, 1f);
            //ButlerCD = new CustomNumberOption(num++, OptionMenu.outsider, "Butler Cooldown", 30f, 10f, 60f, 5f, CooldownFormat);
            RecluseRange = new CustomNumberOption(num++, OptionMenu.outsider, "Recluse Range", 2f, 1f, 4f, 0.25f, MultiplierFormat);

            PoisonerCD = new CustomNumberOption(num++, OptionMenu.minion, "Poisoner Cooldown", 30f, 10f, 60f, 5f, CooldownFormat);
            PoisonerActive = new CustomNumberOption(num++, OptionMenu.minion, "Poisoner Active Time", 10f, 5f, 30f, 5f, CooldownFormat);
            SpyDoTasks = new CustomToggleOption(num++, OptionMenu.minion, "Spy Can Do Tasks", true);
            BaronOutsiders = new CustomNumberOption(num++, OptionMenu.minion, "Baron Outsiders", 2f, 0f, 4f, 1f);
            WomanTransferMax = new CustomNumberOption(num++, OptionMenu.minion, "Scarlet Woman Transfer Max", 3f, 3f, 7f, 1f);

            MaxDemons = new CustomNumberOption(num++, OptionMenu.demon, "Max Demons", 1f, 0f, 3f, 1f);
            ImpWorksOn3 = new CustomToggleOption(num++, OptionMenu.demon, "Imp Transfer Works on 3", true);
        }
    }
}
