namespace BOTCMod.Enums
{
    internal enum CustomRPCs
    {
        // General
        None,
        SyncSettings,
        Register,
        GiveBluff,
        KillInfo,
        MeetingDie,
        ChangeChar,
        ChangeTeam,
        ChangeAlignment,
        EndGame,

        // TB
        WasherTasks,
        Protect,
        UnProtect,
        RavenKill,
        VirginKill,
        Shield,
        UnShield,
        ButlerMaster,
        Poison,
        UnPoison,
        ScarletUsed,

        // SnV
        /*Juggling,

        // BMR
        LunaticLoad,
        Zombify,*/

        SendRpc = 57, // tee hee tadc

        // Experimental
        //MonstaPass,
    }
}
