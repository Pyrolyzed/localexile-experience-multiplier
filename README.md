# Experience Multiplier

A LocalExile mod, and the small LocalExile change it needs: the kill experience multiplier of LocalExile-Mods'
[Fast Campaign](https://github.com/LocalExile/LocalExile-Mods/tree/main/mods/fastcampaign) on its own, with a decimal
multiplier (x1.5, x2.25, x0.5) that Waypoint's settings and `/xp_mult` both take; the passive points a level gives,
the ascendancy points a Labyrinth gives and the passive points a Book of Skill gives; and multipliers for the Atlas
passive points from normal, unique and Nightmare maps, Maven Invitations and pinnacle bosses. What it does, its command
and its settings: [mods/experiencemultiplier/README.md](mods/experiencemultiplier/README.md).

## Why a core patch

LocalExile 0.7.3-beta gives two ascendancy points per Labyrinth, a book's quest points and the Atlas passive points
with nothing a mod can change (passive points per level it already has: its `passive_points_per_level` system setting).
[core-patch/progression-hooks.patch](core-patch/progression-hooks.patch) adds three hooks to the Gateway and uses them in
the Game and Atlas modules:

- `AscendancyRules.AwardPointsHook` (`Func<string award, int points, int>`): the points a Labyrinth award gives, wherever
  the earned points count (the client's budget and the allocation's checks).
- `QuestStaticRewards.BookPointsHook` (`Func<int points, int>`): the passive points a Book of Skill gives, a quest's
  reward book (`QuestStaticRewards.PassivePoints`) and a plain one (`Items.UseSkillBook`, in the Game module).
- `AtlasPointRules.PointsHook` (`Func<AtlasPointRules.Source, int points, int>`): the Atlas passive points each source
  gives (normal, unique and Nightmare maps, Maven Invitations, pinnacle and memory boss books), from the points the game
  counts for it. The Atlas module's total (`AtlasModule.ExpectedAtlasPassivePoints`) and an Atlas Book of Skill's use
  go through it.

A mod sets them when it loads and puts null back when it unloads. It could go upstream as it is.

## Installing

1. **The core patches.** Close LocalExile, then:

   ```powershell
   & 'D:\Games\LocalExile\My Mods\ExperienceMultiplier\core-patch\install-core-patches.ps1' -LocalExile D:\Games\LocalExile\LocalExile
   ```

   See [Core patches](#core-patches) below.
2. **The mod.**
   - **Waypoint, from this repository:** Browse → **Add repository…** → `Pyrolyzed/localexile-experience-multiplier`
     (it reads [mods.json](mods.json)), then install **Experience Multiplier**.
   - **Waypoint, from disk:** **My Mods** → ⋮ → **Install from folder…** → `mods/experiencemultiplier`.
   - **By hand:** copy `mod.json`, `settings.json` and `Server/` from `mods/experiencemultiplier` into
     `Mods/Binaries/experiencemultiplier/`.

**Updating from 2.0:** run the core patch script again before installing 2.1. Its patch now also changes the Atlas
module, and 2.1 doesn't load with the 2.0 patch.

The Gateway log then says `loaded experiencemultiplier` and its settings. Change them in Waypoint (**My Mods** →
Experience Multiplier → settings), or the multiplier in game with `/xp_mult 1.5`; either reloads the mod at once.

## Core patches

`core-patch/install-core-patches.ps1` is the same script in each of these mods that needs a change in LocalExile
([Stash Limits](https://github.com/Pyrolyzed/localexile-stash-limits),
[Genesis 3.27](https://github.com/Pyrolyzed/localexile-genesis-327),
[Pack Scaling](https://github.com/Pyrolyzed/localexile-pack-scaling), this one). It keeps the patches of every mod
installed with it in `<LocalExile>\core-patches\` and builds with all of them, so installing one mod's patch never
takes another's out.

- It checks out the release's own commit of LocalExile (from `release.json`), applies every kept patch, and builds and
  replaces what this mod's patches change (here the Gateway, `app\GameServer.Gateway.dll`, the Game module,
  `Modules\Core\Game\bin\game.dll`, and the Atlas module, `Modules\Core\World\Atlas\bin\atlas.dll`). The originals are kept in `app-original-<version>\` and
  `Modules-original-<version>\<Name>\` the first time.
- **Run it again after every LocalExile update:** an update brings unpatched files, and the mods that need a patch then
  fail to compile (the Gateway log says so). After an update one run builds everything every kept patch changes.
- `-Restore` takes this mod's patch out: what it changed is built again with the other mods' patches, or put back to
  the original.

It needs git and the .NET 10 SDK.

## License

Apache License 2.0, as Fast Campaign, which this is derived from: [LICENSE](LICENSE). Changes from Fast Campaign are
listed at the top of [ExperienceMultiplierMod.cs](mods/experiencemultiplier/Server/ExperienceMultiplierMod.cs).
