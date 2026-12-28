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
    /// <summary>
    /// Updates a mod's tags on Steam given a mod's name.  Does not update the mod itself.
    /// 
    /// Avoids users from receiving an unnecessary mod update as well as preventing Steam from throttling updates
    /// to otherwise unchanged mods.
    /// Supports autocomplete.
    /// </summary>
    [ConsoleCommand(new string[] { CommandName, "mut" })]
    public class UpdateModTags
    {
        /// <summary>
        /// Callback for the steam update.
        /// </summary>
        private static readonly CallResult<SubmitItemUpdateResult_t> SubmitItemUpdateResult =
            CallResult<SubmitItemUpdateResult_t>.Create(OnSubmitItemUpdate);

        public const string CommandName = "mod_UpdateTags";

        public static string Help(string command, bool verbose)
        {
            return $"Alias: mut. Updates a mod's tags on Steam.  Does not update the mod itself.";
        }

        public UpdateModTags()
        {
        }

        public string Execute(string[] tokens)
        {

            ModUtils.LastUpdatedSteamId = null;

            string modName = tokens.Length == 0 ? "" : tokens[0].Trim();

            if (modName == "")
            {
                return "Requires the unique mod name to be provided";
            }

            //Find the mod
            UserMod mod = ModUtils.UserMods.Values.FirstOrDefault(x => string.Compare(x.UniqueModName, modName, true) == 0);

            if (mod == null)
            {
                return $"Unable to find mod with the unique name of '{modName}'.";
            }

            try
            {
                (bool success, string message) = UpdateSteamWorkshopTags(modName);

                if (success) ModUtils.LastUpdatedSteamId = mod.SteamItemId;

                return message;

            }
            catch (System.Exception)
            {
                throw;
            }
            
        }

        private static (bool success, string message) UpdateSteamWorkshopTags(string modName)
        {
            if (String.IsNullOrWhiteSpace(modName))
            {
                return (false, "Requires the unique mod name to be provided");
            }

            //--- Find the mod
            UserMod mod = ModUtils.UserMods.Values.FirstOrDefault(x => string.Compare(x.UniqueModName, modName, true) == 0);
            if (mod == null) return (false, $"Unable to find mod with the unique name of '{modName}'.");

            return SendSteamTagUpdate(mod);
        }

        /// <summary>
        /// Calls the Steam API to update the tags for the given mod.  Returns a tuple indicating success and a message.
        /// </summary>
        /// <param name="mod">The user mod to update tags for.</param>
        /// <returns>A tuple indicating success and a message.</returns>
        private static (bool success, string message) SendSteamTagUpdate(UserMod mod)
        {
            //--- Run the Steam update
            var updateHandle = SteamUGC.StartItemUpdate(
                new AppId_t(Plugin.QuasimorphGameId),
                new PublishedFileId_t(mod.SteamItemId));
            if (updateHandle == UGCUpdateHandle_t.Invalid)
            {
                return (false, "Failed to start the Steam Workshop item update.");
            }

            var tags = mod.SteamTags;
            if (!SteamUGC.SetItemTags(updateHandle, tags, false))
            {
                return (false, "Failed to set the Steam Workshop item tags.");
            }

            var call = SteamUGC.SubmitItemUpdate(updateHandle, "Added tags: 1.1, Quality of Life");
            if (call == SteamAPICall_t.Invalid)
            {
                return (false, "Failed to submit the Steam Workshop item update.");
            }

            SubmitItemUpdateResult.Set(call);
            return (true, $"Submitted tag update for Workshop item {mod.SteamItemId}.");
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