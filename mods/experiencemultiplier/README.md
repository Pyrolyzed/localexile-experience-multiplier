# Experience Multiplier

Multiplies the experience every kill gives, by any amount to two decimal places: x1.5, x2.25, or x0.5 for less. It is
the kill experience part of LocalExile-Mods' [Fast Campaign](https://github.com/LocalExile/LocalExile-Mods/tree/main/mods/fastcampaign)
on its own, whose multiplier is a whole number from 1 to 100.

The multiplier applies where Fast Campaign's does: to a kill's experience after the level penalty, before the character
and its gems gain it. What a kill is left with after the decimal point is rounded at random (2.4 gives 2, or 3 two
times in five), so the multiplier holds on average even for kills worth a few points.

| Command | Does |
|---|---|
| `/xp_mult <0-100>` | sets the kill experience multiplier, e.g. `/xp_mult 1.5` (saved) |
| `/xp_mult` | shows it |

| Setting | Default | |
|---|---|---|
| `multiplier` | 2 | kill experience multiplier, 0 to 100 in steps of 0.01; 1 is the game's own |

Don't turn it on together with Fast Campaign's experience above x1: the two multiply.

Works with LocalExile v0.7.3-beta.
