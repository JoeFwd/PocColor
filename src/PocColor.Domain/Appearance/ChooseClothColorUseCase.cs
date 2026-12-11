namespace PocColor.Domain.Appearance;

/// <summary>
/// Picks the cloth colour a faction's lords and troops are drawn with wherever the game reads it directly, such as
/// the map conversation and party icons. The configured colour wins, then the game's own colour, then the faction's
/// banner colour. A colour
/// with zero alpha is skipped: team-coloured materials multiply by it, and alpha-tested ones then discard every pixel,
/// so the item disappears.
/// </summary>
public sealed class ChooseClothColorUseCase : IChooseClothColorUseCase
{
    // The game's own last-resort cloth colour (CharacterHelper's 4291609515).
    private const uint GameDefaultColor = 0xFFCCC3AB;

    public uint Choose(uint? configuredColor, uint gameColor, uint factionColor)
    {
        if (configuredColor.HasValue && HasAlpha(configuredColor.Value))
        {
            return configuredColor.Value;
        }

        if (HasAlpha(gameColor))
        {
            return gameColor;
        }

        return HasAlpha(factionColor) ? factionColor : GameDefaultColor;
    }

    private static bool HasAlpha(uint argb) => argb >> 24 != 0;
}
