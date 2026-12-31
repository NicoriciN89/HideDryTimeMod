# Changelog

## 1.4.1 - 2026-12-31
- Fixed: a stack of saplings, gut, hides or pelts turned into a single dry item when it finished drying, and the rest was lost. Now every item in the stack dries. This was easiest to hit with "Dry in the backpack".

## 1.4.0 - 2026-12-19
- New preset "Percent of vanilla" (5-200%): everything dries faster or slower, but a bear hide still takes longer than a rabbit pelt.
- New option: dry in the backpack. Off by default.
- New option: items on the ground also dry outdoors. Off by default.
- New option: items within 5 meters of a burning fire or stove dry up to 5 times faster while you are in the same location. Off by default.
- The item texts now show the time left, e.g. "(36% Cured, 8 h left)". The game always named the full drying time, even for a half-dry hide. Can be turned off.
- Fixed: the mod did not load without ModSettings. Now ModSettings is optional: without it there is no menu, and the settings are read from Mods/HideDryTimeMod.json.

## 1.3.0 - 2026-12-19
- New settings now apply right away to hides, gut and saplings that are already in the game: in the backpack, in containers and on the ground. Before, you had to reload the save.
- The Vanilla preset brings back the original drying time without a reload.
- Fixed: the "Drying time" slider of an item stayed in the menu after leaving it without confirming.
- Added Ukrainian, Turkish, Japanese and Korean. The menu now covers every language of the game.
- Corrected item names and descriptions in several translations.
- Checked on The Long Dark 2.61.

## 1.2.0 - 2026-06-07
- Separate drying time for each item type: bear, wolf, rabbit, moose and deer hides, gut, birch and maple saplings (1-336 in-game hours).
- More menu languages.

## 1.0.0 - 2026-05-30
- Initial public release.
- Added ModSettings presets for drying time.
- Added custom drying slider (1-168 in-game hours).
- Patched EvolveItem Awake and Deserialize to apply selected drying duration.
- Added English and Russian localization.
