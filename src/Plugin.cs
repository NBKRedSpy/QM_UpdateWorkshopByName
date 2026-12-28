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



    //public static List<string> FetchAutocompleteOptions(string command, string[] tokens)
    //    {
    //        var modsFilter = Plugin.GameState.Get<mod UserMods.Values.AsQueryable();

    //        string nameQuery = null;

    //        if (tokens.Length != 0 && !string.IsNullOrWhiteSpace(tokens[0]))
    //        {
    //            nameQuery = tokens[0].Trim();

    //            modsFilter = modsFilter.Where(x => x.UniqueModName
    //                .IndexOf(nameQuery, System.StringComparison.OrdinalIgnoreCase) != -1);
    //        }

    //        List<string> results = modsFilter
    //            .Select(x => $"{command} {x.UniqueModName}")
    //        .ToList();

    //        return results;

    //    }

    //}
}