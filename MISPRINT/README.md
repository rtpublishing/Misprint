# MISPRINT

Open this folder in Unity 7000.0.0b2 and play Assets/Midnight.unity. The MISPRINT menu builds the Windows game in the adjacent Play folder. The scene runs native C# code and the included art and audio work offline.

## Reprint

Roll through a red bullet in the first half of a dodge to steal the whole volley. You can carry one copy between rooms. Switch guns to change where the blue volley starts. Your next shot in combat spends it once, even if the round splits.

* Dead Ringer sends it straight out. Nine Lives spreads it wide at close range. Rush Hour fires the pattern in sequence as you move.
* Last Exposure opens it on the first hit. Bank Shot turns it around a corner on a bounce.
* Depth Charge holds it until a target trips the mine. Road Tar sticks it to an enemy until the fuse burns down.

If a bullet kills you, watch the phone at 7 AM. That attack comes back in your gun for the first fight of the next morning. Getting hit by a train or a charging enemy leaves no bullet to copy.

Press V or choose Motion low to turn off camera kicks, impact freezes and bursts of light. The blue preview stays visible.

## First run

Choose Wake up and head north from Dispatch. Clear Ink Market. Paper Cut adds half a wipe charge. Long Wharf pays one sun if you avoid every hit, including shield hits. Follow either street through two more fights to reach the projection room. Press F or X at the projector to see two rewards and their effects. Stand in a pool of light and press again to take one. The other image winds back and the north elevator opens.

The brass gauge shows health in red, ink in blue-green and wipe charge along the bottom. One red segment absorbs one hit. A gold ring around the cross means you have a shield.

Press Tab or Y to open the route map. The blue dot marks your position on the minimap. Brass rooms are clear. Look for the projector to choose a reward and the red gate to find the boss.

Each district has 20 rooms, or 21 in Glass Gardens, including the side street and its workshop. The direct route takes seven rooms from the entrance through the boss. Follow the cross, cartridge or sun symbols for extra health, ammunition or station money. A dressing at full health gives you a shield.

The shuttered stalls in Ink Market, West End and East End open when the street is clear. Approach the counter to see the cost and use F or X to trade ink. Noi reinforces your coat, Lek arranges a safe rail crossing and Dao slows nearby bullets.

The six stages are Low Water, Glass Gardens, Whiteout, After Hours, Longwave and The Foundry. Each has two possible bosses. The first projector offers two weapons with different ranges. The third projector offers another weapon if your pack has room. Other choices are passive items. You can carry three guns. Use the map to check the effects of your items.

Clear both sides of a fork before leaving to earn a shield and a sun. Side stairs lead to optional repairs. Defeat a boss to bank two suns, recover ammunition and restore one health segment. Clearing that stage untouched earns another sun and a shield. Each morning you can spend banked suns on the four traders at the station. New runs reset gear and keep station improvements.

## Controls

| Action | Keyboard and mouse | Controller |
| --- | --- | --- |
| Move | WASD | Left stick |
| Aim and shoot | Hold left click | Right stick |
| Roll | Space or Shift | A or LB |
| Use | F | X |
| Switch gun | R or wheel | RB |
| Catch rounds | Hold Q | LT |
| Spend ink | E | RT |
| Wipe bullets at full charge | Q and E | Both triggers |
| Map | Tab | Y |
| Pause | Escape | Start |

During a standard roll you are safe for the first quarter second. The landing leaves you exposed. Use fixed cover to block incoming rounds. Keep clear of exploding red barrels. The train, furnace and searchlight can also hurt or expose enemies. The floor never pushes the player.

At the title screen press G, then Enter to try a gun. Each trial starts with the same five-shot fan. Press R or RB to compare the next weapon. Roll through a red bullet for another copy. Practice leaves your next morning's shot untouched.

During a run use G to inspect the rack and equip a gun you own. On a touch screen, drag on the left to move and drag in the lower right to aim and fire. Tap the prompt to interact.

## Working on the project

Use the version in ProjectSettings/ProjectVersion.txt. The build includes the artwork, room definitions, sound and a copy of the contributor table from the repository's CREDITS.md. The credits page reads that table directly in the editor.

From the repository root, run `./tools/Unity.ps1 -Test` in PowerShell with Unity closed. Supply `-Editor` with the pinned Unity.exe path if you installed it outside the usual Hub folders.

The campaign test checks both routes, six projection rooms, twelve bosses, weapon interactions and the saved morning shot. It replenishes health on the first two routes to check all exits, then runs twelve attempts at normal health. The controls test drives Unity's Input System, the range tests the guns, and the tour covers the shortest route and older encounters. Logs go to Workshop and captures go to Workshop/Proof.

To compare combat changes, run `./Play/MISPRINT.exe -batchmode -nographics -audit -seeds 3` from the repository root. The player writes `Workshop/Proof/Campaign audit.csv` at 120 ticks per second. Save a copy before repeating the test. This covers three couriers, both lineups and two control policies in each of the 107 combat rooms. Each fight starts with fresh equipment. Add `-observer` for a separate test with a limited view, delayed inputs and imperfect aim. Its timings are assumptions. Use the campaign test for carried equipment, routing and cumulative damage.
