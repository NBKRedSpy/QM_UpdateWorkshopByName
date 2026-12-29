# Quasimorph Update Workshop By Name, Tags Only, and Browse Commands

![thumbnail icon](media/thumbnail.png)

Adds the following commands:


|Command|Alias|Description|
|--|--|--|
|`mod_updateworkshopitem <name>`|mun| Updates a mod by name instead of by id and path. Supports Autocomplete|
|`mod_updatetags <name>`|mut| Updates only the tags of a mod given the name. Supports Autocomplete  |
|`mod_browse <name>`|mb| Opens a browser to a mod by name.|
|`mod_browse <Steam ID>`|mb| Opens a browser to a mod by Steam ID|
|`mod_browse -`|mb| Opens a browser to the last mod that was updated with the update commands.|

Usage:

```
mod_updatebyname foo_mod
mun foo_mod
mod_updatetags foo_mod
mut foo_mod
mod_browse foo_mod
mod_browse 3378744839
mod_browse -
```

# Update By Name (mod_updatebyname)
Behind the scenes, the `mod_updateworkshopitem` command invokes the game's `mod_updateworkshopitem` command, passing in the parameters for the selected mod.
Always updates the thumbnail.

# Update Tags (mod_updatetags)
Updates Steam with the mod's current tags without uploading the mod or the thumbnail.
This allows the user to change the mod's tags without the user getting unnecessary downloads as a "new version".  Also should prevent being throttled from updating the tags of many mods.


# Auto Complete
List all mods by unique name by entering the command name and tab.

Can auto complete a mod name by entering the command, space, part of a mod's name, then tab.

For example: `mod_updatebyname bi` and tab could auto complete to `mod_updatebyname foo_biz`.  

# Support
If you enjoy my mods and want to buy me a coffee, check out my [Ko-Fi](https://ko-fi.com/nbkredspy71915) page.
Thanks!

# Source Code
Source code is available on GitHub at https://github.com/NBKRedSpy/QM_UpdateWorkshopByName

# Change Log:
https://github.com/NBKRedSpy/QM_UpdateWorkshopByName/blob/main/CHANGELOG.md