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

Choose Wake up and head north from Dispatch. Clear Ink Market. Either street reaches the treasure room. Approach the chest and press F or X to open it. Move beside the weapon you want and press the same button again. The other weapon stays behind. Taking your pick opens the north elevator. The minimap tracks your room with a blue dot. Brass marks cleared rooms. The chest leads to treasure and the red gate marks the boss. Use Tab or Y for the station and route maps.

The shuttered stalls in Ink Market, West End and East End open when the street is clear. Approach the counter to see the cost and use F or X to trade ink. Noi reinforces your coat, Lek arranges a safe rail crossing and Dao slows nearby bullets.

The six stages are Low Water, Glass Gardens, Whiteout, After Hours, Longwave and The Foundry. Each has two possible bosses. A vault on the first floor offers two weapons with different ranges. A vault on the third floor offers another weapon if your pack has room. Other choices are passive items. You can carry three guns. Use the map to check the effects of your items.

Clear both sides of a fork before leaving to earn a shield and a sun. Side stairs lead to optional repairs. Defeat a boss to bank two suns, recover ammunition and heal half a heart. Clearing that stage untouched earns another sun and a shield. Each morning you can spend banked suns on the four traders at the station. New runs reset gear and keep station improvements.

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

The campaign test checks both routes, six vaults, twelve bosses, weapon interactions and the saved morning shot. It replenishes health on the first two routes to check all exits, then runs twelve attempts at normal health. The controls test drives Unity's Input System, the range tests the guns, and the tour covers the shortest route and older encounters. Logs go to Workshop and captures go to Workshop/Proof.
