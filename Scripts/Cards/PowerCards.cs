using BaseLib.Utils;
using gunbreaker.Scripts.Characters;
using gunbreaker.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace gunbreaker.Scripts.Cards;

[Pool(typeof(GunbreakerCardPool))]
public sealed class Bloodfest : TestCardModel
{
    public Bloodfest() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self, true) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<ReloadPower>(10)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ReloadPower>(), HoverTipFactory.FromCard<CrystalCartridge>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<ReloadPower>(
            choiceContext, Owner.Creature, DynamicVars[nameof(ReloadPower)].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars[nameof(ReloadPower)].UpgradeValueBy(5);
}

[Pool(typeof(GunbreakerCardPool))]
public sealed class RoyalGuard : TestCardModel
{
    public RoyalGuard() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self, true) { }

    public override string PortraitPath => "res://gunbreaker/images/cards/Royal Guard.png";
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<RoyalGuardPower>(4)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<RoyalGuardPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<RoyalGuardPower>(
            choiceContext, Owner.Creature, DynamicVars[nameof(RoyalGuardPower)].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars[nameof(RoyalGuardPower)].UpgradeValueBy(2);
}

[Pool(typeof(GunbreakerCardPool))]
public sealed class TankMastery : TestCardModel
{
    public TankMastery() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self, true) { }

    public override string PortraitPath => "res://gunbreaker/images/cards/Tank Mastery.png";
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<PlatingPower>(6)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<PlatingPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<PlatingPower>(
            choiceContext, Owner.Creature, DynamicVars[nameof(PlatingPower)].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars[nameof(PlatingPower)].UpgradeValueBy(2);
}

[Pool(typeof(GunbreakerCardPool))]
public sealed class Superbolide : TestCardModel
{
    public Superbolide() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self, true) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<StrengthPower>(5), new PowerVar<DexterityPower>(3)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<StrengthPower>(), HoverTipFactory.FromPower<DexterityPower>(),
            HoverTipFactory.FromPower<IntangiblePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var self = Owner.Creature;
        await PowerCmd.Apply<StrengthPower>(choiceContext, self, DynamicVars.Strength.BaseValue, self, this);
        await PowerCmd.Apply<DexterityPower>(choiceContext, self, -DynamicVars.Dexterity.BaseValue, self, this);
        await PowerCmd.Apply<IntangiblePower>(choiceContext, self, 1, self, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Strength.UpgradeValueBy(2);
        DynamicVars.Dexterity.UpgradeValueBy(-1);
    }
}

[Pool(typeof(GunbreakerCardPool))]
public sealed class Continuation : TestCardModel
{
    public Continuation() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self, true) { }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ContinuationPower>(), HoverTipFactory.FromPower<StrengthPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<ContinuationPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
