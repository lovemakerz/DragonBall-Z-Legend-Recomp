# DragonBall Z Legend Recomp

[English](README.md) · [Téléchargements Windows et Linux](https://github.com/lovemakerz/DragonBall-Z-Legend-Recomp/releases/latest)

Recompilation PC non officielle de *Dragon Ball Z Legends* sur PlayStation, développée par **LoVeMaKeRz avec l’assistance de l’IA**. Ce dépôt contient le [code source C#](src), les versions jouables, la documentation et les fichiers pour les lanceurs. Le jeu reste en japonais.

## Compiler les sources

Installez le SDK .NET 10 et Python 3.10 ou plus récent. Depuis la racine du dépôt, lancez les commandes suivantes. Le premier lancement nécessite un accès à NuGet.

```sh
dotnet run --project tests/Controls.csproj -c Release
python3 build.py
```

Sous Windows, utilisez `py -3 build.py`. Les deux archives x64 et leurs sommes SHA-256 se trouvent dans `Releases/1.1.72/`. Décompressez celle de votre système et suivez les étapes ci-dessous. La compilation se fait sans disque.

Le dépôt contient le [point d’entrée](src/Program.cs), les [modules C# générés et corrigés](src/generated), le [moteur RecompOne et son interface modifiés](src/runtime-local), les [ressources](assets) et les [tests](tests). Une régénération des modules écraserait les corrections locales. LICENSE-RecompOne couvre RecompOne. Les autres composants conservent leurs licences respectives.

## Jouer

1. Téléchargez le ZIP Windows x64 ou le tar.gz Linux x64 dans Releases. Décompressez l’archive dans un dossier accessible en écriture. Les deux versions incluent .NET et nécessitent OpenGL.
2. Utilisez votre disque japonais **SLPS-00355**. Placez un seul fichier CUE et toutes ses pistes BIN dans le dossier `game/`. Respectez les noms du CUE, majuscules comprises. Aucune image disque ni aucun BIOS ne sont fournis.
3. Lancez `DBZLegends.exe` sous Windows ou `./Jouer.sh` sous Linux. Au besoin, exécutez d’abord `chmod +x DBZLegends Jouer.sh`.

**Select + Start** ou **Échap** ouvre le menu PC. Start seul reste disponible dans le jeu. F11 bascule le plein écran. Choisissez le format classique 4:3 ou les combats en 16:9. CRT Easymode est actif au premier lancement. Le jeu mémorise votre choix, y compris si vous désactivez le shader.

La version 1.1.72 réduit les fissures entre les parois fixes en combat 16:9. Certains rochers éloignés peuvent encore sembler flotter. Pour comparer, lancez le jeu avec la variable `DBZ_DECOR=off`.

## Lanceurs et mises à jour

- [RecompLauncher](https://github.com/elripalda/RecompLauncher/blob/main/docs/DEVELOPERS.md) peut lire [recomplauncher.json](recomplauncher.json). Sélectionnez le fichier .cue et laissez toutes les pistes à côté.
- Dans [Quiver Launcher](https://github.com/QuiverLauncher/quiver-launcher), ajoutez le dépôt `https://github.com/lovemakerz/DragonBall-Z-Legend-Recomp`. Choisissez l’archive de votre système puis DBZLegends.exe ou DBZLegends si nécessaire. Suivez l’étape 2 ou conservez votre disque hors de l’installation.
- Les autres lanceurs peuvent passer le chemin absolu du CUE en premier argument ou définir `DBZ_CUE`. L’argument est prioritaire. Entourez les chemins contenant des espaces de guillemets.
- Sauvegardez `carda.sav`, `cardb.sav`, `settings.json`, `intro.txt`, `mods/` et `game/` avant une mise à jour. En cas d’échec, consultez `ERREUR_DEMARRAGE.log`. Pour signaler un problème, précisez la version, le système, la carte graphique et les étapes pour le reproduire. Retirez les chemins personnels et ne joignez aucun fichier du jeu.

## Crédits

Le projet utilise RecompOne (voir LICENSE-RecompOne) et les [shaders Libretro](https://github.com/libretro/slang-shaders). Les archives incluent les licences et mentions des composants. Les contenus et marques du jeu appartiennent à leurs titulaires respectifs. Projet indépendant sans affiliation avec les éditeurs d’origine.
