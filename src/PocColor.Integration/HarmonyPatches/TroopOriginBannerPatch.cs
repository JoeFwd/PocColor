using System;
using System.Reflection;
using Harmony.DependencyInjection.Patches;
using HarmonyLib;
using PocColor.Domain.Appearance;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.Core;

namespace PocColor.Integration.HarmonyPatches;

/// <summary>
/// PartyGroupAgentOrigin and PartyAgentOrigin answer Party.MapFaction.Banner when the party has no leader hero, and
/// the mission reads that answer for shields, banner bearers and formation icons. The getters are not virtual and no
/// model or mission event chooses this banner, so a postfix lets <see cref="IChooseTroopBannerUseCase"/> decide.
/// </summary>
public sealed class TroopOriginBannerPatch : IPatch
{
    private static IChooseTroopBannerUseCase _chooseTroopBannerUseCase;
    private readonly Type _originType;

    public TroopOriginBannerPatch(IChooseTroopBannerUseCase chooseTroopBannerUseCase, Type originType)
    {
        _chooseTroopBannerUseCase = chooseTroopBannerUseCase;
        _originType = originType;
    }

    public MethodInfo TargetMethod => AccessTools.PropertyGetter(_originType, nameof(IAgentOriginBase.Banner));

    public MethodInfo PatchMethod => AccessTools.Method(typeof(TroopOriginBannerPatch), nameof(Postfix));

    public PatchType PatchType => PatchType.Postfix;

    private static void Postfix(IAgentOriginBase __instance, ref Banner __result)
    {
        try
        {
            if (__instance.BattleCombatant is not PartyBase { MobileParty: { } mobileParty } party)
            {
                return;
            }

            bool isWarParty = mobileParty.PartyComponent is WarPartyComponent;
            bool gameGaveFactionBanner = __result != null && __result == party.MapFaction?.Banner;

            if (_chooseTroopBannerUseCase.CarriesPartyBanner(party.LeaderHero != null, isWarParty, gameGaveFactionBanner))
            {
                __result = party.Banner ?? __result;
            }
        }
        catch (Exception exception)
        {
            System.Diagnostics.Trace.WriteLine(exception);
        }
    }
}
