namespace PocColor.Domain.Appearance;

public interface IChooseClothColorUseCase
{
    uint Choose(uint? configuredColor, uint gameColor, uint factionColor);
}
