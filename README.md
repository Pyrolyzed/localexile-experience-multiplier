# Experience Multiplier

A LocalExile mod: the kill experience multiplier of LocalExile-Mods'
[Fast Campaign](https://github.com/LocalExile/LocalExile-Mods/tree/main/mods/fastcampaign), on its own, with a decimal
multiplier (x1.5, x2.25, x0.5) that Waypoint's settings and `/xp_mult` both take. What it does, its command and its
setting: [mods/experiencemultiplier/README.md](mods/experiencemultiplier/README.md).

## Installing

A script mod: no build, nothing to patch.

- **Waypoint, from this repository:** Browse → **Add repository…** → `Pyrolyzed/localexile-experience-multiplier` (it
  reads [mods.json](mods.json)), then install **Experience Multiplier**.
- **Waypoint, from disk:** **My Mods** → ⋮ → **Install from folder…** → `mods/experiencemultiplier`.
- **By hand:** copy `mod.json`, `settings.json` and `Server/` from `mods/experiencemultiplier` into
  `Mods/Binaries/experiencemultiplier/`.

The Gateway log then says `loaded experiencemultiplier` and `kill experience x2`. Change the multiplier in Waypoint
(**My Mods** → Experience Multiplier → settings) or in game with `/xp_mult 1.5`; either reloads the mod at once.

## License

Apache License 2.0, as Fast Campaign, which this is derived from: [LICENSE](LICENSE). Changes from Fast Campaign are
listed at the top of [ExperienceMultiplierMod.cs](mods/experiencemultiplier/Server/ExperienceMultiplierMod.cs).
