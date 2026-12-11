using PocColor.Domain.Appearance;
using Xunit;

namespace PocColor.Domain.Tests.Appearance;

public sealed class ChooseClothColorUseCaseTests
{
    private const uint Configured = 0xFF112233;
    private const uint Game = 0xFF445566;
    private const uint Faction = 0xFFAA0000;
    private const uint Transparent = 0x00000000;
    private const uint GameDefault = 0xFFCCC3AB;

    private readonly ChooseClothColorUseCase _chooseClothColorUseCase = new();

    [Fact]
    public void Configured_colour_wins_over_the_game_colour()
    {
        Assert.Equal(Configured, _chooseClothColorUseCase.Choose(Configured, Game, Faction));
    }

    [Fact]
    public void Game_colour_is_kept_when_nothing_is_configured()
    {
        Assert.Equal(Game, _chooseClothColorUseCase.Choose(null, Game, Faction));
    }

    [Fact]
    public void Transparent_game_colour_falls_back_to_the_faction_colour()
    {
        Assert.Equal(Faction, _chooseClothColorUseCase.Choose(null, Transparent, Faction));
    }

    [Fact]
    public void Transparent_configured_colour_is_skipped()
    {
        Assert.Equal(Game, _chooseClothColorUseCase.Choose(Transparent, Game, Faction));
    }

    [Fact]
    public void Every_colour_transparent_falls_back_to_the_game_default()
    {
        Assert.Equal(GameDefault, _chooseClothColorUseCase.Choose(Transparent, Transparent, Transparent));
    }

    [Fact]
    public void Partly_transparent_colour_is_still_used()
    {
        const uint halfAlpha = 0x80445566;

        Assert.Equal(halfAlpha, _chooseClothColorUseCase.Choose(null, halfAlpha, Faction));
    }
}
