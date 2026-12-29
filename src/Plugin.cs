using MGSC;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Reflection;
using static MGSC.ConsoleDaemon;

namespace QM_UpdateWorkshopByName
{
    public static class Plugin
    {
        public const uint QuasimorphGameId = 2059170;

        public static Logger Logger { get; private set; } = new Logger();

        public static State GameState;

        [Hook(ModHookType.BeforeBootstrap)]
        public static void BeforeBootstrap(IModContext context)
        {
            GameState = context.State;
        }

    }
}