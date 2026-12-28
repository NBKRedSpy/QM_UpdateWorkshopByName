using MGSC;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Threading;
using UnityEngine;

namespace QM_UpdateWorkshopByName
{
    [ConsoleCommand(new string[] { CommandName, "mut" })]
    public class UpdateByTag
    {
        private static readonly CallResult<SubmitItemUpdateResult_t> SubmitItemUpdateResult =
            CallResult<SubmitItemUpdateResult_t>.Create(OnSubmitItemUpdate);

        public const string CommandName = "mod_UpdateTags";

        public static string Help(string command, bool verbose)
        {
            return $"Alias: mut. Updates a mod's tags on Steam.  Does not update the mod itself.";
        }

        public UpdateByTag()
        {
        }

        public string Execute(string[] tokens)
        {

            string workshopId = tokens.Length == 0 ? "" : tokens[0].Trim();
            


            const UInt64 steamId = 3865390801;
            const UInt64 gameId = Plugin.QuasimorphGameId;

            var updateHandle = SteamUGC.StartItemUpdate(
                new AppId_t(Plugin.QuasimorphGameId),
                new PublishedFileId_t(steamId));
            if (updateHandle == UGCUpdateHandle_t.Invalid)
            {
                return "Failed to start the Steam Workshop item update.";
            }

            //var tags = new List<string> { "1.1", "Quality of Life" };
            var tags = new List<string> { "XXXX" };
            if (!SteamUGC.SetItemTags(updateHandle, tags, false))
            {
                return "Failed to set the Steam Workshop item tags.";
            }

            var call = SteamUGC.SubmitItemUpdate(updateHandle, "Added tags: 1.1, Quality of Life");
            if (call == SteamAPICall_t.Invalid)
            {
                return "Failed to submit the Steam Workshop item update.";
            }

            SubmitItemUpdateResult.Set(call);
            return $"Submitted tag update for Workshop item {steamId}.";
        }

        private static void OnSubmitItemUpdate(SubmitItemUpdateResult_t result, bool ioFailure)
        {
            if (ioFailure || result.m_eResult != EResult.k_EResultOK)
            {
                Plugin.Logger.LogError($"Steam Workshop tag update failed: {result.m_eResult} (I/O failure: {ioFailure}).");
                return;
            }

            Plugin.Logger.Log($"Steam Workshop tags updated for item {result.m_nPublishedFileId}.");
        }

        public static List<string> FetchAutocompleteOptions(string command, string[] tokens)
        {
            return new List<string>();
        }
        //public static List<string> FetchAutocompleteOptions(string command, string[] tokens)
        //{
        //    var modsFilter = UserMods.Values.AsQueryable();

        //    string nameQuery = null;

        //    if (tokens.Length != 0 && !string.IsNullOrWhiteSpace(tokens[0]))
        //    {
        //        nameQuery = tokens[0].Trim();

        //        modsFilter = modsFilter.Where(x => x.UniqueModName
        //            .IndexOf(nameQuery, System.StringComparison.OrdinalIgnoreCase) != -1);
        //    }

        //    List<string> results = modsFilter
        //        .Select(x => $"{CommandName} {x.UniqueModName}")
        //    .ToList();

        //    return results;

        //}

        public static bool IsAvailable()
        {
            return true;
        }

        public static bool ShowInHelpAndAutocomplete()
        {
            return true;
        }
    }
}