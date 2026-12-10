// Experience Multiplier: Fast Campaign's kill experience multiplier (LocalExile-Mods' fastcampaign, Apache-2.0), on its
// own and with a decimal multiplier: 1.5 gives half again the experience, 0.5 half of it. Also the passive points a
// level gives, the ascendancy points a Labyrinth gives and the passive points a Book of Skill gives.
//
// Changed from Fast Campaign: only the experience part (no movement speed, /fast or language), the multiplier is a
// number instead of a whole number and may be below 1, and the fraction a kill's experience is left with is rounded at
// random, so the multiplier holds on average even for kills worth a few points. The passive and ascendancy points are
// this mod's own.
//
// Points per level is LocalExile's own Progression.PassivePointsPerLevel (its passive_points_per_level system setting).
// AscendancyRules.AwardPointsHook and QuestStaticRewards.BookPointsHook come with the core patch in core-patch/.
using System.Globalization;

public sealed record ExperienceMultiplierSettings(double Multiplier, int PassivePointsPerLevel,
    int AscendancyPointsPerLabyrinth, int SkillBookPoints);

public sealed class ExperienceMultiplierMod : IMod, IDisposable
{
    const double Min = 0, Max = 100;
    const int GameAscendancyPoints = 2;

    Func<string, int, int>? _awardPoints;
    Func<int, int>? _bookPoints;
    bool _setsPointsPerLevel;

    public void Load(IModContext mod)
    {
        var settings = mod.Settings<ExperienceMultiplierSettings>();
        double multiplier = Math.Clamp(settings.Multiplier, Min, Max);
        int perLevel = Math.Clamp(settings.PassivePointsPerLevel, 1, 100);
        int perLabyrinth = Math.Clamp(settings.AscendancyPointsPerLabyrinth, GameAscendancyPoints, 20);
        int perBook = Math.Clamp(settings.SkillBookPoints, 0, 100);
        string id = mod.Manifest.Id;

        // A change saves the setting, which reloads the mod; the new load reads it back.
        if (multiplier != 1)
            GameEvents.Experience.Add(id, gain => gain.Experience = Multiply(gain.Experience, multiplier));

        // LocalExile sets it from its system settings when it starts and on /reload: set again as an area is entered.
        if (perLevel != 1)
        {
            _setsPointsPerLevel = true;
            GameServer.Core.World.Progression.PassivePointsPerLevel = perLevel;
            GameEvents.PlayerEntered.Add(id, player =>
            {
                GameServer.Core.World.Progression.PassivePointsPerLevel = perLevel;
                return Task.CompletedTask;
            });
        }

        // Two a Labyrinth in the game: every award gives perLabyrinth instead.
        if (perLabyrinth != GameAscendancyPoints)
            AscendancyRules.AwardPointsHook = _awardPoints = (award, points) => perLabyrinth;

        // One a book in the game (a quest reward worth 2: two books' worth).
        if (perBook != 1)
            QuestStaticRewards.BookPointsHook = _bookPoints = points => points * perBook;

        GameEvents.Command(id, "xp_mult", $"/xp_mult <{Min}-{Max}> (kill experience multiplier, decimals allowed)", (conn, args) =>
        {
            if (args.Length != 1 || !TryRead(args[0], out double value) || value < Min || value > Max)
                return conn.Commands!.Reply($"Usage: /xp_mult <{Min}-{Max}>, e.g. /xp_mult 1.5  now: x{Show(multiplier)}");
            value = Math.Round(value, 2);
            mod.SaveSettings(settings with { Multiplier = value });
            return conn.Commands!.Reply($"Kill experience is now x{Show(value)}.");
        });

        mod.Log($"kill experience x{Show(multiplier)}, {perLevel} passive point(s) per level, " +
            $"{perLabyrinth} ascendancy points per Labyrinth, {perBook} passive point(s) per Book of Skill");
    }

    // Unloading (a reload, /mod_disable): the game's points again. GameEvents subscriptions are released by the host.
    public void Dispose()
    {
        if (_awardPoints is not null && AscendancyRules.AwardPointsHook == _awardPoints) AscendancyRules.AwardPointsHook = null;
        if (_bookPoints is not null && QuestStaticRewards.BookPointsHook == _bookPoints) QuestStaticRewards.BookPointsHook = null;
        if (_setsPointsPerLevel)
            GameServer.Core.World.Progression.PassivePointsPerLevel = SystemSettings.Default.PassivePointsPerLevel;
    }

    // The experience times the multiplier; a fraction left over adds one point with that chance (2.4 is 2 or 3, 3 at 40%).
    static uint Multiply(uint experience, double multiplier)
    {
        double exact = experience * multiplier;
        if (exact >= uint.MaxValue) return uint.MaxValue;
        double whole = Math.Floor(exact);
        return (uint)whole + (Random.Shared.NextDouble() < exact - whole ? 1u : 0u);
    }

    // "1.5" and, typed with a decimal comma, "1,5".
    static bool TryRead(string text, out double value) =>
        double.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value) && double.IsFinite(value);

    static string Show(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);
}
