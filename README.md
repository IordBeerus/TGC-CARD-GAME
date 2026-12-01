# TGC Card Game

Unity reconstruction of **Card Shop Simulator** (`OPNeonGames`), rebuilt from the shipped Android build
with AssetRipper and brought back to a playable state.

- **Unity version:** `6000.0.66f2`
- **Render pipeline:** built-in
- **Platform targets:** Windows (standalone) and WebGL
- **C# source:** 700 scripts under `mygameproject/Assets/Scripts/Assembly-CSharp`, plus the
  `Assets/Editor` tooling used to repair the ripped project

## Layout

```
mygameproject/            Unity project (open this folder in Unity Hub)
  Assets/
    Scripts/Assembly-CSharp   decompiled + repaired game code (700 files)
    Editor/                   RipFix tooling (build, audits, console fixes)
    RipFixes/                 assets edited by the RipFix tools
    1_Game/Scenes/            game scenes
    Mesh, Texture2D, Sprite, Material, ...   ripped game assets
  Packages/                 package manifest (packages-lock.json included)
  ProjectSettings/          project settings, build order, quality levels
AuxiliaryFiles/           AssetRipper path map + recovered game assemblies
PlayInBrowser.bat / .ps1  serves the WebGL build on localhost:8080 and opens it
```

## Opening / building

1. Open `mygameproject` in Unity `6000.0.66f2`.
2. `Tools > RipFix > Build WebGL` writes the browser build to `../WebGLBuild`.
3. Double-click `PlayInBrowser.bat` (serves `WebGLBuild` on `http://localhost:8080`).
4. `Tools > RipFix > Play WebGL Build In Browser` does the same thing from inside the editor.

Other `Tools > RipFix` entries restore things the ripper lost: `Restore Sprite Padding`,
`Fix Ripped Scene References`, `Fix Console Errors`, `Audit Missing Assets`, `Preview Customers`,
`Pathfinding On Main Thread`.

## What is *not* in this repository

The full working folder is about 28 GB, which GitHub cannot host. Excluded by `.gitignore`:

| Excluded | Size | Why |
| --- | --- | --- |
| `mygameproject/Library` | 14 GB | Unity's local cache, regenerated on first open |
| `WindowsBuild/` | 5 GB | built player (`TCGCardShop.exe`) |
| `WebGLBuild/` | 1.2 GB | built player, includes a 1.2 GB `.data.unityweb` |
| `mygameproject/RipFixBackup` | 888 MB | pre-edit backups of assets |
| 12 asset files in `Assets/Mesh` + `Assets/1_Game/Scenes/StartOptimized.unity` | 3.3 GB | each is over GitHub's 100 MB per-file limit |

Everything else (scripts, editor tooling, project settings, packages, prefabs, textures, sprites,
materials, shaders, audio, and the remaining meshes) is committed.
