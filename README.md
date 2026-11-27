# DyeingAPI for Quest

CGNik's DyeingAPI v8, built for the Quest client. It adds the three colorless materials that dyed leather, canvas and rope start from, and keeps the same `DyeRecipe` calls a dye mod uses on PC.

Original: https://github.com/CG-Nik/DyeingAPI

## Install

Headset: put these in the headset's Mods folder, or take them from the Download board:

- `DyeingAPI.dll` (this build)
- `MateriaLib-Quest.dll`, Circl's own Quest build of MateriaLib, from the v1.4.1 release of https://github.com/Circl-NoE/ATTMateriaLib

```
/sdcard/Android/data/com.Alta.ATownshipTale/files/MelonLoader/com.Alta.ATownshipTale/Mods/
```

Server: CGNik's own PC `DyeingAPI.dll` v8 and Circl's `MateriaLib.dll`, as always. A Quest is never a server, so this build is the player side only.

## What the player's side does

- Puts Colorless Leather (10201), Colorless Canvas (10202) and Colorless Rope (10203) in the game's material list, with the same greys as on PC. The server sends an item's material as a number. Without the material the headset keeps drawing the item's old look.
- Keeps the list of dye recipes that mods register, so a dye mod's code runs unchanged.

Dipping an item in a liquid is decided by the server. The Quest build patches nothing.

## Differences from the PC DLL

| PC v8 | Quest build |
|---|---|
| `DyeRecipe` is a `HashedGeneralValue<DyeRecipe>` | A plain class: the Quest game cannot grow a new kind of its own value list. `Create`, `Initialize`, `Register`, `GetValidDyeRecipe`, `All`, `Count`, `Get`, `Hash`, `name` and every field are there with the same names and arguments |
| `OnTriggerEnterPatch` on the liquid container | Left out: only a server dyes |
| One failing `SetUpDyeRecipes` handler stops the ones after it | Each handler runs on its own and a failure is logged |
| Copies a look with `Object.Instantiate<Material>` | Copies it with the plain `Object.Instantiate` and keeps it from `Resources.UnloadUnusedAssets` |
| | Logs one line per colorless material once MateriaLib has listed them |

## Porting a mod that uses it

Your `DyeRecipe.Create` calls and the three `SetUpDyeRecipes` events stay as they are. Reference this DLL, Circl's `MateriaLib-Quest.dll` and the LemonLoader IL2CPP assemblies, and use `MelonGame("Alta", "Att_Quest")`. CGNiksCustomMaterialVariants for Quest is a worked example.

## Building

`build.ps1` builds `quest\DyeingAPI.Quest.csproj` into `build\`. Put LemonLoader's `net8` folder and its generated `Il2CppAssemblies` in `lemon\`, and Circl's `MateriaLib-Quest.dll` in `lib\`.

## Credits

DyeingAPI is by CGNik, under the MIT licence. MateriaLib is by Circl. Quest port by Shadow.

This is an unofficial, fan made mod for A Township Tale. It is not affiliated with or endorsed by the owners or developers of A Township Tale.
