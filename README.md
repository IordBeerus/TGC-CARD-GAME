# TGC Card Game

Unity reconstruction of **Card Shop Simulator** (`OPNeonGames`), rebuilt from the shipped Android build
with brought back to a playable state.

- **Unity version:** `6000.0.66f2`
- **Render pipeline:** built-in
- **Platform targets:** Windows (standalone) and WebGL
- **C# source:** 700 scripts under `mygameproject/Assets/Scripts/Assembly-CSharp`, plus the
  `Assets/Editor` tooling used to repair the ripped project

## Play in the browser

**https://iordbeerus.github.io/TGC-CARD-GAME/**

Same page, also mirrored on Vercel: **https://tgc-card-game.vercel.app/**

Same page, also mirrored on Netlify: **https://andwasm.netlify.app/**

The Vercel project serves only `docs/` (about 25 MB, under Hobby's 100 MB CLI upload
limit); the 1.2 GB of game data still comes from `raw.githubusercontent.com` in both
cases. Redeploy it by hand after a rebuild:

```bash
cd docs && vercel deploy --prod --yes
```

The project is not linked to the GitHub repo, so a `git push` will not redeploy it
(a repo-root build would have no `index.html` and could take over the production URL).

GitHub Pages is configured with its source set to the `docs/` folder of `main`, so that address
serves `docs/index.html` directly. The game data is too large for a Pages site
(1 GB cap) and too large for one git file (100 MB cap), so it lives in `web-data/` as 13 ~90 MB
parts. The page downloads them from `raw.githubusercontent.com` (which allows cross-origin
reads), stitches them back into the original gzip file, unpacks it in the browser and hands the
result to Unity. Expect a ~1.2 GB download the first time; the browser caches the parts, and the
part URLs carry the data file's hash so a rebuild is picked up instead of a stale copy.

Regenerate the pieces after a new Unity build:

```bash
python tools/split_web_data.py        # WebGLBuild/Build/WebGLBuild.data.unityweb -> web-data/
python tools/build_docs_player.py     # Unity template + chunk loader -> docs/
```

To try the same page locally, serve the **repository root** (not `docs/`) and open `/docs/`:

```bash
python -m http.server 8080 --bind 127.0.0.1
# then http://127.0.0.1:8080/docs/
```

The page uses `web-data/` relative to itself on localhost and GitHub's raw URLs online.
For the full-fat local build instead, run `PlayInBrowser.bat` (serves `WebGLBuild/` on port 8080).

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
docs/                     GitHub Pages player (index.html + loader/framework/wasm)
web-data/                 the WebGL data file split into 13 parts + manifest.json
tools/                    split_web_data.py, build_docs_player.py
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
| `WebGLBuild/` | 1.2 GB | built player, includes a 1.2 GB `.data.unityweb` (its data file is in `web-data/`) |
| `mygameproject/RipFixBackup` | 888 MB | pre-edit backups of assets |
| 12 asset files in `Assets/Mesh` + `Assets/1_Game/Scenes/StartOptimized.unity` | 3.3 GB | each is over GitHub's 100 MB per-file limit |

Everything else (scripts, editor tooling, project settings, packages, prefabs, textures, sprites,
materials, shaders, audio, and the remaining meshes) is committed.
