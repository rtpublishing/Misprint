# Work on Misprint

Fork it and try something. If you have an idea but don't write code, open an issue. A sketch, a short clip or a few sentences about where you got stuck can be enough.

## Working on Unity

Fork [Misprint](https://github.com/rtpublishing/Misprint/fork) and create a branch from the latest `main` in your fork. You can work on several branches and open a draft pull request for each one. A fork lets you keep developing while another change is in review.

Open `MISPRINT/` with Unity 7000.0.0b2 and play `Assets/Midnight.unity`. Commit each asset with its `.meta` file. Keep the same metadata when moving an asset so Unity retains its references. Leave the build, import cache and user settings out of the pull request.

Test your change in the editor. For a complete Windows build and test, close the editor and run `./tools/Unity.ps1 -Test`. Include the route, gun or controller you tested in the pull request. A failed run and a stuck room are different findings. Report both.

## Before you submit

You keep ownership of your original work. A community submission lets Rising Tide include it in Misprint, including commercial releases. We credit the work we use. A pull request alone gives you no share of sales and costs you nothing.

You may share your edited fork publicly for noncommercial collaboration and testing. Rising Tide has final say on commercial decisions. A merged pull request gives you no permission to release a commercial version or use Misprint assets separately. [Get written approval](LICENSE.md#commercial-releases-and-standalone-assets) before doing either.

If you want to negotiate a co-development deal, [open a co-development issue](https://github.com/rtpublishing/Misprint/issues/new?template=co-development.md) and tag @rtpublishing. Describe the idea and who is involved. Keep proposed budgets, private contact details and unpublished work out of the issue. Agree on [co-development terms](LICENSE.md#co-development) with Rising Tide before submitting the work.

## Send a change

1. Click **Fork** on GitHub. Clone your fork using the URL under **Code**, then open the repository folder.
2. Make a branch for one change, for example `git switch -c fix/ink-market-door`.
3. Test Unity as described above. For a browser change, run `node build.mjs` and open `Misprint-Midnight.html` in a browser. Try your change.
4. Add or update your row in [CREDITS.md](CREDITS.md). Include everyone who helped and use the names they want to see in the game.
5. Run `npm ci --ignore-scripts` once, then `npm test`. If you need help testing, open a draft pull request and say what you tried.
6. Commit your changes and push your branch to your fork. Open a pull request to the original repository's `main` branch. Explain how to see the change. A short clip helps with movement, timing and sound.

Rising Tide Publishing (@rtpublishing) controls merges into `main`. Justin Paulsen reviews submissions on its behalf. You can keep working in your fork whether or not a change is merged.

## How credit works

The build reads the table in [CREDITS.md](CREDITS.md). Use your GitHub handle in column one, your preferred public name in column two and what you contributed in column three. Your handle can double as your name. For a collaborator without a GitHub account, use a dash in the first column. Keep your own row up to date and keep other contributors' credits intact.

Select **Credits** on the title screen to check the result. Pull requests retain their public byline even when they stay in a fork. Merged work keeps its commit history and appears in the game's credits. If you submit work through an issue, include your preferred credit so Justin can add it when he uses the work. Use your GitHub no-reply email for commits if you want to keep your email private.

Only submit material you have permission to share. Identify outside work and its license in the pull request. Read the [project terms](LICENSE.md) before submitting.
