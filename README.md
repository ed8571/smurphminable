# SmurphMinable

A RimWorld 1.7 mod. Color-codes mineable ore rocks and the deep-drill resource
overlay, one color per resource, configurable in the mod settings.

Deliberately small: one Harmony patch on the deep-resource overlay, a runtime
colorable comp for the rocks, and one color picker per resource in the mod
settings.

- Every resource rock (steel, silver, gold, uranium, plasteel, jade,
  components, obsidian, ...) gets its own color, applied both to the rock
  itself and to the deep-drill overlay grid.
- Ships with a default palette; **Reset to defaults** restores it.
- Rocks without a built-in default keep their vanilla color until you pick one.

## Requirements

- RimWorld **1.7**
- [Harmony](https://github.com/pardeike/HarmonyRimWorld/releases/latest) (must load before this mod)

## Installation (Windows)

1. Grab the latest release zip (`smurphminable-<version>.zip`) from the
   [Releases page](../../releases/latest).
2. Extract it into the game's `Mods` folder, e.g. for a Steam install:

   ```
   C:\Program Files (x86)\Steam\steamapps\common\RimWorld\Mods\
   ```

   The zip already contains a single `smurphminable` folder, so after
   extraction you should have `Mods\smurphminable\About\About.xml` (use
   *Extract All…* and move the folder in if your extractor adds its own
   wrapper).
3. In RimWorld's mod list, enable **Harmony** first, then **SmurphMinable**.

## Building from source

Any machine with the .NET SDK (see `Source/global.json`) -
the game itself is not needed to compile:

```
git clone https://github.com/ed8571/smurphminable
cd smurphminable\Source
dotnet build SmurphMinable.slnx --configuration Release
```

The built assembly lands in `Assemblies/`. CI builds and publishes a release
zip on every `X.Y.Z` tag.

## Acknowledgements

- Based on [Colorblind Minerals](https://steamcommunity.com/sharedfiles/filedetails/?id=1424338139)
  by tiagocc0 and [Colored deep resources](https://steamcommunity.com/sharedfiles/filedetails/?id=3203269467)
  by Kikohi and Sarg.
- Development augmented by [Mistral AI](https://mistral.ai).
