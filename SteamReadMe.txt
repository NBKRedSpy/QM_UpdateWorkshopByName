[h1]Quasimorph Update Workshop By Name, Tags Only, and Browse Commands[/h1]


Adds the following commands:
[table]
[tr]
[td]Command
[/td]
[td]Alias
[/td]
[td]Description
[/td]
[/tr]
[tr]
[td][i]mod_updateworkshopitem <name>[/i]
[/td]
[td]mun
[/td]
[td]Updates a mod by name instead of by id and path. Supports Autocomplete
[/td]
[/tr]
[tr]
[td][i]mod_updatetags <name>[/i]
[/td]
[td]mut
[/td]
[td]Updates only the tags of a mod given the name. Supports Autocomplete
[/td]
[/tr]
[tr]
[td][i]mod_browse <name>[/i]
[/td]
[td]mb
[/td]
[td]Opens a browser to a mod by name.
[/td]
[/tr]
[tr]
[td][i]mod_browse <Steam ID>[/i]
[/td]
[td]mb
[/td]
[td]Opens a browser to a mod by Steam ID
[/td]
[/tr]
[tr]
[td][i]mod_browse -[/i]
[/td]
[td]mb
[/td]
[td]Opens a browser to the last mod that was updated with the update commands.
[/td]
[/tr]
[/table]

Usage:
[code]
mod_updatebyname foo_mod
mun foo_mod
mod_updatetags foo_mod
mut foo_mod
mod_browse foo_mod
mod_browse 3378744839
mod_browse -
[/code]

[h1]Update By Name (mod_updatebyname)[/h1]

Behind the scenes, the [i]mod_updateworkshopitem[/i] command invokes the game's [i]mod_updateworkshopitem[/i] command, passing in the parameters for the selected mod.
Always updates the thumbnail.

[h1]Update Tags (mod_updatetags)[/h1]

Updates Steam with the mod's current tags without uploading the mod or the thumbnail.
This allows the user to change the mod's tags without the user getting unnecessary downloads as a "new version".  Also should prevent being throttled from updating the tags of many mods.

[h1]Auto Complete[/h1]

List all mods by unique name by entering the command name and tab.

Can auto complete a mod name by entering the command, space, part of a mod's name, then tab.

For example: [i]mod_updatebyname bi[/i] and tab could auto complete to [i]mod_updatebyname foo_biz[/i].

[h1]Support[/h1]

If you enjoy my mods and want to buy me a coffee, check out my [url=https://ko-fi.com/nbkredspy71915]Ko-Fi[/url] page.
Thanks!

[h1]Source Code[/h1]

Source code is available on GitHub at https://github.com/NBKRedSpy/QM_UpdateWorkshopByName

[h1]Change Log:[/h1]

https://github.com/NBKRedSpy/QM_UpdateWorkshopByName/blob/main/CHANGELOG.md
