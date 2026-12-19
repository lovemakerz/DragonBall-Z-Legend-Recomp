# DragonBall Z Legend Recomp

[Français](README.fr.md) · [Windows and Linux downloads](https://github.com/lovemakerz/DragonBall-Z-Legend-Recomp/releases/latest)

An unofficial PC recompilation of *Dragon Ball Z Legends* for PlayStation, developed by **LoVeMaKeRz with AI assistance**. This repository includes the [C# source code](src), builds, documentation and launcher metadata. The original game is in Japanese.


![16:9 HD Style](images/01.png)

## Build from source

Use the .NET 10 SDK and Python 3.10+ from the repository root. NuGet access is required on the first build.

```sh
dotnet run --project tests/Controls.csproj -c Release
python3 build.py
```

On Windows use `py -3 build.py`. Find both x64 archives and SHA-256 checksums in `Releases/1.1.72/`. Extract one and follow the play instructions below. No disc is needed to compile.

The [entry point](src/Program.cs), [generated C# modules with game-specific fixes](src/generated), [modified RecompOne runtime and UI](src/runtime-local), [assets](assets) and [tests](tests) are included. Regenerating the modules without reapplying local changes would discard those fixes. LICENSE-RecompOne applies to RecompOne. Other components retain their own licenses.

## Play

1. Download the Windows x64 ZIP or Linux x64 tar.gz from Releases. Extract it to a writable folder. Both builds include the .NET runtime and require OpenGL.
2. Use your own Japanese disc **SLPS-00355**. Put one CUE sheet and all its BIN tracks in the extracted `game/` folder. Filenames must match the CUE exactly, including case. No disc image or BIOS is included.
3. Run `DBZLegends.exe` on Windows or `./Jouer.sh` on Linux. If needed, run `chmod +x DBZLegends Jouer.sh` first.

Press **Select + Start** or **Esc** for the PC menu. Start alone goes to the game. F11 toggles fullscreen. Choose classic 4:3 or widescreen 16:9 battles. CRT Easymode is enabled on first launch. Changing or disabling it persists across launches.

Version 1.1.72 reduces gaps between static cliff faces in widescreen battles. Some distant rocks may still appear detached. For a comparison, launch with `DBZ_DECOR=off`.

## Launchers and updates

- [RecompLauncher](https://github.com/elripalda/RecompLauncher/blob/main/docs/DEVELOPERS.md) can read [recomplauncher.json](recomplauncher.json). Select the .cue file when prompted. Keep all tracks beside it.
- In [Quiver Launcher](https://github.com/QuiverLauncher/quiver-launcher), add the repository URL `https://github.com/lovemakerz/DragonBall-Z-Legend-Recomp`. Pick the archive for your OS and select DBZLegends.exe or DBZLegends if prompted. Follow step 2 or keep your game outside the installation.
- Other launchers can pass the absolute path to the CUE as the first argument or set `DBZ_CUE`. The argument takes priority. Quote paths containing spaces.
- Back up `carda.sav`, `cardb.sav`, `settings.json`, `intro.txt`, `mods/` and `game/` before updating. See `ERREUR_DEMARRAGE.log` if startup fails. Report the version, OS, GPU and steps to reproduce. Remove personal paths and never upload game files.

## Credits

Built with RecompOne (see LICENSE-RecompOne) and [Libretro shaders](https://github.com/libretro/slang-shaders). Component licenses and notices are included in the archives. Game content and trademarks belong to their respective owners. This independent project is unaffiliated with the original publishers.
