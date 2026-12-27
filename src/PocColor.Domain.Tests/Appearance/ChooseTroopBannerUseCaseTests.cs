using PocColor.Domain.Appearance;
using Xunit;

namespace PocColor.Domain.Tests.Appearance;

public sealed class ChooseTroopBannerUseCaseTests
{
    private readonly ChooseTroopBannerUseCase _chooseTroopBannerUseCase = new();

    [Fact]
    public void Lordless_war_party_given_its_faction_banner_carries_its_party_banner()
    {
        Assert.True(_chooseTroopBannerUseCase.CarriesPartyBanner(false, true, true));
    }

    [Fact]
    public void Party_led_by_a_hero_keeps_its_leader_clan_banner()
    {
        Assert.False(_chooseTroopBannerUseCase.CarriesPartyBanner(true, true, true));
    }

    [Fact]
    public void Lordless_garrison_or_caravan_keeps_the_game_banner()
    {
        Assert.False(_chooseTroopBannerUseCase.CarriesPartyBanner(false, false, true));
    }

    [Fact]
    public void Banner_the_game_took_from_elsewhere_is_kept()
    {
        Assert.False(_chooseTroopBannerUseCase.CarriesPartyBanner(false, true, false));
    }
}
