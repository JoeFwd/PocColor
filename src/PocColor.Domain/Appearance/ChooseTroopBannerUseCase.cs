namespace PocColor.Domain.Appearance;

/// <summary>
/// Picks the banner a party's troops carry in battle on their shields, banner poles and formation icons. The game
/// gives a party with no leader hero its map faction's banner, so a lordless war band of a clan inside a kingdom
/// fights under the king's arms. Such a band carries its party banner instead, which for a war party is its clan's
/// banner: the one a lord of that clan would carry. Garrisons, militia, caravans and villagers are not war parties
/// and keep the game's choice.
/// </summary>
public sealed class ChooseTroopBannerUseCase : IChooseTroopBannerUseCase
{
    public bool CarriesPartyBanner(bool hasLeaderHero, bool isWarParty, bool gameGaveFactionBanner)
    {
        return !hasLeaderHero && isWarParty && gameGaveFactionBanner;
    }
}
