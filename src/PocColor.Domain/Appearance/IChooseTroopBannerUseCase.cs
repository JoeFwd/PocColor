namespace PocColor.Domain.Appearance;

public interface IChooseTroopBannerUseCase
{
    bool CarriesPartyBanner(bool hasLeaderHero, bool isWarParty, bool gameGaveFactionBanner);
}
