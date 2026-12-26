using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace gunbreaker.Scripts.Cards;

public abstract class FangContinuation : TestCardModel
{
    protected FangContinuation() : base(0, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy, false) { }

    protected override HashSet<CardTag> CanonicalTags => [GunbreakerTags.Continuation];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(9, ValueProp.Move)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<WeakPower>()];

    protected virtual int HitsAgainstWeak => 1;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target!;
        // Check the chosen target before damage can remove its powers.
        bool isWeak = target.HasPower<WeakPower>();
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .WithHitCount(isWeak ? HitsAgainstWeak : 1)
            .Execute(choiceContext);

        if (isWeak)
            await AfterHittingWeakTarget(choiceContext, cardPlay);
    }

    protected virtual Task AfterHittingWeakTarget(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        Task.CompletedTask;

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);
}

[Pool(typeof(TokenCardPool))]
public sealed class JugularRip : FangContinuation
{
    public override string PortraitPath => "res://gunbreaker/images/cards/Jugular Rip.png";
    protected override int HitsAgainstWeak => 2;
}

[Pool(typeof(TokenCardPool))]
public sealed class AbdomenTear : FangContinuation
{
    public override string PortraitPath => "res://gunbreaker/images/cards/Abdomen Tear.png";
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [.. base.CanonicalVars, new BlockVar(9, ValueProp.Move)];

    protected override async Task AfterHittingWeakTarget(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }
}

[Pool(typeof(TokenCardPool))]
public sealed class EyeGouge : FangContinuation
{
    public override string PortraitPath => "res://gunbreaker/images/cards/Eye Gouge.png";
    protected override IEnumerable<DynamicVar> CanonicalVars => [.. base.CanonicalVars, new CardsVar(2)];

    protected override async Task AfterHittingWeakTarget(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }
}
