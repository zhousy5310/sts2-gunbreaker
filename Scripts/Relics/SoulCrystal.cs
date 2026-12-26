using BaseLib.Abstracts;
using BaseLib.Utils;
using gunbreaker.Scripts.Cards;
using gunbreaker.Scripts.Characters;
using gunbreaker.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace gunbreaker.Scripts.Relics;

public abstract class GunbreakerStarterRelic : CustomRelicModel
{
    protected abstract int StartingReload { get; }

    public override RelicRarity Rarity => RelicRarity.Starter;
    protected override string PackedIconOutlinePath => PackedIconPath;
    protected override string BigIconPath => PackedIconPath;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<ReloadPower>(StartingReload)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ReloadPower>(), HoverTipFactory.FromCard<CrystalCartridge>()];

    public override async Task BeforeCombatStart()
    {
        Flash();
        await PowerCmd.Apply<ReloadPower>(
            new ThrowingPlayerChoiceContext(), Owner.Creature, DynamicVars[nameof(ReloadPower)].BaseValue,
            Owner.Creature, null);
    }
}

[Pool(typeof(GunbreakerRelicPool))]
public sealed class SoulCrystal : GunbreakerStarterRelic
{
    protected override int StartingReload => 5;
    public override string PackedIconPath => "res://Gunbreaker.png";
    public override RelicModel GetUpgradeReplacement() => ModelDb.Relic<RefinedSoulCrystal>();
}

[Pool(typeof(GunbreakerRelicPool))]
public sealed class RefinedSoulCrystal : GunbreakerStarterRelic
{
    protected override int StartingReload => 15;
    public override string PackedIconPath => "res://gunbreaker/images/relics/RefinedSoulCrystal.png";
}
