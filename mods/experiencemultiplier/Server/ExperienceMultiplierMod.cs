// Experience Multiplier: Fast Campaign's kill experience multiplier (LocalExile-Mods' fastcampaign, Apache-2.0), on its
// own and with a decimal multiplier: 1.5 gives half again the experience, 0.5 half of it.
//
// Changed from Fast Campaign: only the experience part (no movement speed, /fast or language), the multiplier is a
// number instead of a whole number and may be below 1, and the fraction a kill's experience is left with is rounded at
// random, so the multiplier holds on average even for kills worth a few points.
using System.Globalization;

public sealed record ExperienceMultiplierSettings(double Multiplier);

public sealed class ExperienceMultiplierMod : IMod
{
    const double Min = 0, Max = 100;

    public void Load(IModContext mod)
    {
        double multiplier = Math.Clamp(mod.Settings<ExperienceMultiplierSettings>().Multiplier, Min, Max);
        string id = mod.Manifest.Id;

        // A change saves the setting, which reloads the mod; the new load reads it back.
        if (multiplier != 1)
            GameEvents.Experience.Add(id, gain => gain.Experience = Multiply(gain.Experience, multiplier));

        GameEvents.Command(id, "xp_mult", $"/xp_mult <{Min}-{Max}> (kill experience multiplier, decimals allowed)", (conn, args) =>
        {
            if (args.Length != 1 || !TryRead(args[0], out double value) || value < Min || value > Max)
                return conn.Commands!.Reply($"Usage: /xp_mult <{Min}-{Max}>, e.g. /xp_mult 1.5  now: x{Show(multiplier)}");
            value = Math.Round(value, 2);
            mod.SaveSettings(new ExperienceMultiplierSettings(value));
            return conn.Commands!.Reply($"Kill experience is now x{Show(value)}.");
        });

        mod.Log($"kill experience x{Show(multiplier)}");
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
