using MGSC;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Threading;
using UnityEngine;

namespace QM_UpdateWorkshopByName
{
    [ConsoleCommand(new string[] { CommandName, "mun" })]
    public class ModUpdateByName
    {
        public const string CommandName = "mod_updatebyname";

        public static string Help(string command, bool verbose)
        {
            return $"Updates a Steam Workshop mod by name.  Usage: {CommandName} <unique mod name>.  Supports auto complete.";
        }

        static ModUpdateByName()
        {
        }

        public string Execute(string[] tokens)
        {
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

            UpdateSteamWorkshopItemCommand workshopCommand = new UpdateSteamWorkshopItemCommand();

            try
            {

                string result = workshopCommand.Execute(new string[] {
                    mod.SteamItemId.ToString(), mod.ContentPath, "true" });

                ModUtils.LastUpdatedSteamId = mod.SteamItemId;

                return result;

            }
            catch (System.Exception)
            {
                ModUtils.LastUpdatedSteamId = null;
                throw;
            }
        }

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