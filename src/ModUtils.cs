using MGSC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QM_UpdateWorkshopByName
{
    internal static class ModUtils
    {
        /// <summary>
        /// The last mod's steam ID that was updated.
        /// Used for the default of mod_browse if no arguments are provided.
        /// </summary>
        public static ulong? LastUpdatedSteamId { get; set; } = null;

        public static UserMods UserMods => Plugin.GameState.Get<UserMods>();

        /// <summary>
        /// Returns a list of mod names with the command's name prefixed.
        /// Used to autocomplete mods by name.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="query"></param>
        /// <returns></returns>
        public static List<string> FetchAutoCompleteOptions(string command, string query)
        {
            var modsFilter = UserMods.Values.AsQueryable();

            string nameQuery = null;

            if (!string.IsNullOrWhiteSpace(query))
            {
                nameQuery = query.Trim();

                modsFilter = modsFilter.Where(x => x.UniqueModName
                    .IndexOf(nameQuery, System.StringComparison.OrdinalIgnoreCase) != -1);
            }

            List<string> results = modsFilter
                .Select(x => $"{command} {x.UniqueModName}")
            .ToList();

            return results;

        }

        /// <summary>
        /// Parses the auto complete from the console command line.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="tokens"></param>
        /// <returns></returns>
        public static List<string> FetchAutocompleteOptionsFromConsole(string command, string[] tokens)
        {

            string query = null;

            if (tokens.Length != 0 && !string.IsNullOrWhiteSpace(tokens[0]))
            {
                query = tokens[0].Trim();
            }
            else
            {
                return new List<string> { "Requires a mod  name to be provided for auto complete." };
            }

            List<string> results = FetchAutoCompleteOptions(command, query);

            return results;
        }


    }
}
