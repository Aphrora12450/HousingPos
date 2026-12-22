# HousingPos

> **本仓库是基于 [Bluefissure/HousingPos](https://github.com/Bluefissure/HousingPos) 修改的版本。 / This repository is a modified version based on [Bluefissure/HousingPos](https://github.com/Bluefissure/HousingPos).**
> Original author: Bluefissure. Modifications by 极光.
> Main changes: China/global Dalamud API 15 support (15.0.4.3 / net10.0); decoration permission is no longer required to save interior layouts; one-click fast placement via MakePlace; full Chinese localization. See the [commit history](https://github.com/Aphrora12450/HousingPos/commits/master) and [Releases](https://github.com/Aphrora12450/HousingPos/releases).

[![CN doc](https://img.shields.io/badge/doc-%E4%B8%AD%E6%96%87-brightgreen)](https://github.com/Aphrora12450/HousingPos/blob/master/README_CN.md)

HousingPos is a Dalamud plugin that reads and saves FF14 housing furniture position presets. It can save the current housing furniture placement presets and apply them later.

![quicker_27a98420-c717-4735-b3d6-5c331655c59d.png](https://i.loli.net/2021/01/18/GS6HkexFmKjJn5v.png)

## Installation

### Install from the plugin repository (recommended)

Add the following URL in Dalamud's "Settings → Experimental → Custom Plugin Repositories":

`https://raw.githubusercontent.com/Aphrora12450/HousingPos/master/pluginmaster.json` (China build)

For the global client use: `https://raw.githubusercontent.com/Aphrora12450/HousingPos/master/pluginmaster-global.json`

Then open the plugin installer, search for `HousingPos` and install it.

### Manual installation

You can also download the zip from [Releases](https://github.com/Aphrora12450/HousingPos/releases), or load the compiled `HousingPos.dll` as a dev plugin. The original plugin repository page is [here](https://github.com/Bluefissure/DalamudPlugins/tree/Bluefissure).

Use `/xhouse` in the game to open the config panel.

## Instructions

Please clear the furniture list before entering the room. The furniture list is then read automatically when you enter the house (this modified version no longer requires decoration permission, and you do not need to open the `Housing-Indoor Furnishings` page).

BDTH: After enabling it, it will integrate with [BDTHPlugin](https://github.com/LeonBlade/BDTHPlugin). Clicking on the set button will automatically invoke the BDTH placement command.

### One-click placement with MakePlace

Requires the [MakePlacePlugin](https://github.com/jawslouis/MakePlacePlugin) (the China/global compatible build) to be installed and loaded.

1. Go inside your own house and switch to Rotate mode in the furnishing menu.
2. Open `/xhouse`, enable `MakePlace`, then click `Apply all (MakePlace)`.
3. MakePlace imports the current HousingPos preset and quickly places every furniture item it can match.

Note: MakePlace only moves matching furniture that is already placed in the house; it does not take items from your inventory or storage. MakePlace's selected-floor and placement-interval settings still apply. This integration currently supports HousingPos interior presets only.

### Import/Export Of The Whole House

Copy：Copy the furniture list to the clipboard. At the same time, you will be prompted: Copied ? items to your clipboard. For purchasing furniture only, please use `Import` / `Export` to save the preset.

Export：Export the furniture position preset to the clipboard. Hint：Exported ? items to your clipboard.

Import：Import the furniture position preset from the clipboard. Hint：Imported ? items to your clipboard.  

### Create/Export Group Of Furnitures

Group：
- Click the `group` button to enter the group mode. Furniture can be added to the group. The first furniture will be used as a benchmark, and the rest will be calculated by relative coordinates.    
- After selection, click the `grouping` button to exit the group mode. The grouped furniture will be added to the data of the first furniture. At this time, the furniture combination can be exported by using `Single Export`.
- Check `Single Export` to export a furniture or group separately.  
- For application grouping, you need to manually change the coordinates of the benchmark furniture at **XYZR** *(consistent with BDTH coordinates)*, and then the rest of the furniture in the group will automatically calculate the updated coordinates.  
### Draw on screen

Draw on screen：Draw items on screen.  

### Export and Import with Cloud

Cloud Upload / Cloud Download：
- Just like The Whole House's Import / Export,You can change the Server Address in the interface that appears after clicking `Cloud Upload`.If you want, you can set up [the Back End](https://github.com/lclichen/BackendForHousingPos) yourself.

- [IMEPlugin](https://github.com/Bluefissure/IMEPlugin) is recommended for Chinese input.

- Optional input contents: Tags (You can `Add Custom Tags`), Uploader (`Anonymous` optional).

## FAQs

- Can I use it to steal others' housing presets?

  The original only lets you read the furniture list of a house **which you can decorate**. This modified version drops that check: the current interior furniture layout is read as soon as you enter a house you can visit (indoor furniture only). Please only export or use someone else's layout with the owner's permission.

## Acknowledgements

- Original author: [Bluefissure](https://github.com/Bluefissure), original repository: [Bluefissure/HousingPos](https://github.com/Bluefissure/HousingPos), and all contributors to the original project.
- This repository is a modified version of the original project, maintained by 极光.
