using BaseLib.Utils;
using gunbreaker.Scripts.Characters;
using gunbreaker.Scripts.Powers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace gunbreaker.Scripts.Cards;

public abstract class ReloadGuard(int cost, CardRarity rarity, int block, int reload)
    : TestCardModel(cost, CardType.Skill, rarity, TargetType.Self, true)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(block, ValueProp.Move), new PowerVar<ReloadPower>(reload)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ReloadPower>(), HoverTipFactory.FromCard<CrystalCartridge>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        await PowerCmd.Apply<ReloadPower>(
            choiceContext, Owner.Creature, DynamicVars[nameof(ReloadPower)].BaseValue, Owner.Creature, this);
    }
}

[Pool(typeof(GunbreakerCardPool))]
public sealed class Nebula() : ReloadGuard(2, CardRarity.Uncommon, block: 16, reload: 5)
{
    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(4);
}

[Pool(typeof(GunbreakerCardPool))]
public sealed class Aurora : TestCardModel
{
    public Aurora() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self, true) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<RegenPower>(3)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<RegenPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<RegenPower>(
            choiceContext, Owner.Creature, DynamicVars[nameof(RegenPower)].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars[nameof(RegenPower)].UpgradeValueBy(2);
}

[Pool(typeof(GunbreakerCardPool))]
public sealed class Trajectory : TestCardModel
{
    public Trajectory() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self, true) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int count = DynamicVars.Cards.IntValue;
        await CardPileCmd.Draw(choiceContext, count, Owner);
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, count);
        var chosen = await CardSelectCmd.FromHandForDiscard(choiceContext, Owner, prefs, null, this);
        await CardCmd.Discard(choiceContext, chosen);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1);
}
