# Misprint

The city keeps printing the same day. You deliver the news.

A twin-stick shooter about a rabbit with a paper route and a fairly serious ammunition problem. Roll through a bullet to steal the whole volley. Fire it straight back, spread it through a shotgun or hide it in a mine. The bullet that kills you becomes your first shot tomorrow.

**[Open the Unity project](MISPRINT/)** · [Controls and first run](MISPRINT/README.md) · [Submit a change](CONTRIBUTING.md) · [Credits](CREDITS.md)

| Ink Market | The Paper Hound |
| --- | --- |
| ![The courier taking fire in Ink Market](docs/ink-market.jpg) | ![The Paper Hound at the Dog Track](docs/paper-hound.jpg) |

**Want to work on it?** Fork the game, try something and send a pull request. We credit everyone whose work we use in the repository and in the game. Art, sound, playtesting and writing count too.

You can edit the game, publish a noncommercial fork, share playable builds and submit changes. Rising Tide Publishing owns the official `main` branch. Justin Paulsen reviews submissions for Rising Tide.

Rising Tide has final say on all commercial decisions, including releases of forks and co-developed versions. Get written approval from Rising Tide before any commercial use or [standalone use of Misprint assets](LICENSE.md#commercial-releases-and-standalone-assets), even if you plan to give the assets away.

**Interested in co-development?** [Start a discussion with Rising Tide](https://github.com/rtpublishing/Misprint/issues/new?template=co-development.md) before submitting work for a commercial project. Rising Tide can mediate between teams and takes a 3% share on agreed co-development projects. [Read the terms](LICENSE.md#co-development) before you start.

[How to contribute](CONTRIBUTING.md) · [Credits](CREDITS.md) · [Controls and first run](docs/playing.md) · [Reuse terms](LICENSE.md)

## Play and edit in Unity

Add the [MISPRINT folder](MISPRINT/) to Unity Hub with **7000.0.0b2**, the version in [ProjectVersion.txt](MISPRINT/ProjectSettings/ProjectVersion.txt). After the first import, open [Midnight.unity](MISPRINT/Assets/Midnight.unity) and press Play. The project includes its art, sound, campaign, packages and import settings.

On the title screen press **G**, then **Enter**. Each gun starts with the same five-shot fan. Use **R** or **RB** to try the next one. Choose **Wake up** to start the six-stage campaign.

Build with **MISPRINT → Build Windows edition**. The game appears in `Play/MISPRINT.exe` alongside the project. On Windows you can also close the editor and run the build and playtests from the repository root.

```powershell
./tools/Unity.ps1 -Test
```

| What you're changing | Start here |
| --- | --- |
| Guns and stolen attacks | [Weapons](MISPRINT/Assets/Scripts/Weapons.cs), [Reprint](MISPRINT/Assets/Scripts/Reprint.cs) |
| Movement, enemies and bosses | [Footwork](MISPRINT/Assets/Scripts/Footwork.cs), [Enemies](MISPRINT/Assets/Scripts/Enemies.cs), [Judges](MISPRINT/Assets/Scripts/Judges.cs) |
| Streets, vaults and upgrades | [Campaign](MISPRINT/Assets/Resources/Campaign.json), [Journey](MISPRINT/Assets/Scripts/Journey.cs) |
| Lighting and camera | [StreetLight](MISPRINT/Assets/Scripts/StreetLight.cs), [Exposure](MISPRINT/Assets/Scripts/Exposure.cs), [Ink Screen](MISPRINT/Assets/Resources/InkScreen.shader) |
| Artwork, sound and test routes | [Resources](MISPRINT/Assets/Resources), [CampaignTest](MISPRINT/Assets/Scripts/CampaignTest.cs) |

## Browser edition

The earlier Midnight Impact edition is preserved at the repository root. It has separate gameplay code and saves. The six-stage campaign and Reprint are in Unity.

From the repository root with Node.js 24 installed, run

```sh
node build.mjs
```

Open `Misprint-Midnight.html` in your browser. Press Enter to start or H for controls. The HTML contains the game, artwork, music and fonts. You can run it offline. After an edit, rebuild and refresh.

## Repository checks

```sh
npm ci --ignore-scripts
npm test
```

The GitHub checks validate Unity's asset references, packages and campaign routes, then build and play the browser edition. Run the Windows command above for actual Unity gameplay tests. For a quick check without installing the rendering dependency, run `npm run test:quick`.

### Browser sources

| If you want to change | Start here |
| --- | --- |
| A street, its exits or enemy encounters | [city.js](src/city.js), [engine.js](src/engine.js) |
| Drawing streets, props and attack warnings | [island.js](src/island.js), [place.js](src/place.js), [district.js](src/district.js) |
| Guns, combat or bosses | [arsenal.js](src/arsenal.js), [action.js](src/action.js), [battles.js](src/battles.js) |
| Residents, deliveries and shops | [courier.js](src/courier.js), [merchants.js](src/merchants.js) |
| Controls, menus or boss entrances | [run.js](src/run.js), [interface.js](src/interface.js), [feature.js](src/feature.js) |
| Music or sound effects | [music.js](src/music.js) |
| Art and sprite placement | [art](art/), [anchors.txt](scenery/anchors.txt) |

This is the Midnight Impact browser build. The game uses JavaScript, Canvas and Web Audio. [build.mjs](build.mjs) joins the scripts in [module order](src/modules.json) and embeds them in [the HTML shell](src/shell.html). Add new scripts to that list. Keep generated HTML and test captures out of commits.
