# Experience Multiplier

How fast a character grows: the experience every kill gives, the passive points a level gives, the ascendancy points a
Labyrinth gives, the passive points a Book of Skill gives and the Atlas passive points each of their sources gives.

The kill experience multiplier is that of LocalExile-Mods' [Fast Campaign](https://github.com/LocalExile/LocalExile-Mods/tree/main/mods/fastcampaign)
on its own, with any amount to two decimal places: x1.5, x2.25, or x0.5 for less (Fast Campaign's is a whole number
from 1 to 100). It applies where Fast Campaign's does: to a kill's experience after the level penalty, before the
character and its gems gain it. What a kill is left with after the decimal point is rounded at random (2.4 gives 2, or 3
two times in five), so the multiplier holds on average even for kills worth a few points.

| Command | Does |
|---|---|
| `/xp_mult <0-100>` | sets the kill experience multiplier, e.g. `/xp_mult 1.5` (saved) |
| `/xp_mult` | shows it |

| Setting | Default | |
|---|---|---|
| `multiplier` | 2 | kill experience multiplier, 0 to 100 in steps of 0.01; 1 is the game's own |
| `passivePointsPerLevel` | 1 | passive skill points each level up gives, 1 to 100 |
| `ascendancyPointsPerLabyrinth` | 2 | ascendancy points each Labyrinth gives the first time, 2 to 20 |
| `skillBookPoints` | 1 | passive skill points each Book of Skill gives, 0 to 100 (a quest reward worth 2 gives twice this) |
| `atlasNormalMaps` | 1 | multiplier of the Atlas points from normal maps (the game: 1 per bonus objective, up to 100) |
| `atlasUniqueMaps` | 1 | multiplier of the Atlas points from unique maps (the game: 1 per bonus objective, up to 10) |
| `atlasNightmareMaps` | 1 | multiplier of the Atlas points from Nightmare (tier 17) maps (the game: 1 per bonus objective, up to 5) |
| `atlasMavenInvitations` | 1 | multiplier of the Atlas points from Maven Invitations (the game: 1 per invitation, up to 11) |
| `atlasPinnacleBosses` | 1 | multiplier of the Atlas points from the pinnacle bosses' Atlas Books of Skill (the game: 1 per book, 6 books) |

The Atlas multipliers go from 0 to 100 in steps of 0.01. The defaults of all the points settings are the game's own, so
they change nothing until you set them.

## The points settings

LocalExile works the points out from what a character has done every time, so each setting counts for everything
already done: the levels the character has, the Labyrinths it has finished, the books it has used. The new total shows
from the next area you enter (or the next level up).

- **Passive points per level** is LocalExile's own `passive_points_per_level` system setting: at a value other than 1
  the mod sets it while it runs, and puts LocalExile's back when it is turned off. Lowering it takes back the last
  passives allocated past the new total, as the game does.
- **Books of Skill** are the campaign's quest books: each gives its quest's points (1, or 2 for one reward) times this
  setting. The Deal with the Bandits reward is not a book and stays as it is. Lowering it takes back passives as above.
- **Atlas points:** each source's points as the game counts them, times its multiplier, rounded down: normal maps at
  x2 give 2 a map, 200 for all 100; at x1.5, 3 for every 2 maps. The game's limits stay on what it counts (100
  normal, 10 unique, 5 Nightmare maps), and the memory bosses' books keep their 2 points. LocalExile never takes Atlas
  points back, so lowering a multiplier or turning the mod off keeps the points a character has; new ones come once the
  lower total passes them.
- **Ascendancy points per Labyrinth** only goes up from the game's 2. LocalExile refuses to load a character whose
  ascendancy nodes cost more points than it has: **before you lower it or turn the mod off, refund the extra
  ascendancy points** (or a character that spent them will not load until you set it back).

## Needs

LocalExile v0.7.3-beta, with this repository's core patch for the ascendancy, book and Atlas settings (the
repository's README says how to install it). Without it the mod does not load, the kill experience multiplier included.

Don't turn it on together with Fast Campaign's experience above x1: the two multiply.
