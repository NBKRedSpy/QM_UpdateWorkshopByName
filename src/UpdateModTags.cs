using MGSC;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Threading;
using System.Threading.Tasks;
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
        public const string CommandName = "mod_updatetags";

        public static string Help(string command, bool verbose)
        {
            return $"[Alias: mut] Updates *only* a mod's tags on Steam.  Does not update the mod itself.";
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
            catch (System.Exception ex)
            {
                string errorMessage = $"An error occurred while attempting to update the Steam Workshop tags for mod '{modName}'.";     
                Plugin.Logger.LogError(errorMessage, ex);

                return errorMessage;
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
        /// Calls the Steam API to update the tags for the given mod.  
        /// Returns immediately.  On success, will send a confirmation message to the dev console once the Steam API callback is received.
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

            var call = SteamUGC.SubmitItemUpdate(updateHandle, $"Updating tags: {string.Join(", ", tags)}");

            if (call == SteamAPICall_t.Invalid)
            {
                return (false, "Failed to submit the Steam Workshop item update.");
            }

            //Fire and forget.  The console doesn't support async and blocks the thread.
            var callResult = CallResult<SubmitItemUpdateResult_t>.Create(OnSteamUpdateCallComplete);
            callResult.Set(call);

            return (true, $"Steam Workshop tags update submitted for item {mod.SteamItemId} with tags '{string.Join(",", mod.SteamTags)}'." +
                $"\nAwaiting confirmation from Steam API.");
        }


        /// <summary>
        /// Updates the dev console directly with the result of the tag update request.
        /// </summary>
        /// <param name="result"></param>
        /// <param name="ioFailure"></param>
        private static void OnSteamUpdateCallComplete(SubmitItemUpdateResult_t result, bool ioFailure)
        {
            DevConsole devConsole = UI.Get<DevConsole>();

            if (ioFailure || result.m_eResult != EResult.k_EResultOK)
            {
                devConsole.AppendOutput($"Steam Workshop tag update failed: {result.m_eResult} (I/O failure: {ioFailure}).");
            }

            string modName = ModUtils.UserMods.Values.FirstOrDefault(x => x.SteamItemId == result.m_nPublishedFileId.m_PublishedFileId)
                ?.UniqueModName ?? $"Unknown Mod. ID: {result.m_nPublishedFileId}";

            devConsole.AppendOutput($"Steam Workshop tags updated for mod {modName}.");

        }

        ///// <summary>
        ///// Submits the Steam Tag update as an async call instead of the API's callback code.
        ///// </summary>
        ///// <param name="call"></param>
        ///// <returns></returns>
        //private static async Task<(bool success, string message)> LogSubmitItemUpdateResultAsync(SteamAPICall_t call)
        //{
        //    var completion = new TaskCompletionSource<(SubmitItemUpdateResult_t result, bool ioFailure)>();
        //    var callResult = CallResult<SubmitItemUpdateResult_t>.Create((callbackResult, callbackIoFailure) =>
        //    {
        //        completion.TrySetResult((callbackResult, callbackIoFailure));

        //        UI.Get<DevConsole>().AppendOutput($"Steam Workshop tag update callback received: Result={callbackResult.m_eResult}, I/O Failure={callbackIoFailure}");
        //    });
        //    callResult.Set(call);

        //    var (result, ioFailure) = await completion.Task;


        //    //Todo - not sure what this is for.
        //    //GC.KeepAlive(callResult);

        //    if (ioFailure || result.m_eResult != EResult.k_EResultOK)
        //    {
        //        return (false, $"Steam Workshop tag update failed: {result.m_eResult} (I/O failure: {ioFailure}).");
        //    }

        //    return (true, $"Steam Workshop tags updated for item {result.m_nPublishedFileId}.");
        //}

        public static List<string> FetchAutocompleteOptions(string command, string[] tokens)
        {
            return ModUtils.FetchAutocompleteOptionsFromConsole(CommandName, tokens);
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