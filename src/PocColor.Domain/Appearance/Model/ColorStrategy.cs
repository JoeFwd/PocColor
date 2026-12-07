namespace PocColor.Domain.Appearance.Model;

public enum ColorStrategy
{
    Unresolved,
    RandomConfigured,
    RandomPaired,
    FixedPair,
    BannerFirstTwo,
    BannerFirstTwoRandomOrder,
    BannerRandomColors,

    // Sets no clothing colours, so the game's own colours stay.
    KeepVanilla
}
