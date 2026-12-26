using BaseLib.Abstracts;
using gunbreaker.Scripts.Cards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace gunbreaker.Scripts.Powers;

public abstract class OnContinuationPower : CustomPowerModel
{
    public abstract override string CustomPackedIconPath { get; }
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override string CustomBigBetaIconPath => CustomPackedIconPath;

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (Owner.Player is null || cardPlay.Card.Owner != Owner.Player ||
            !cardPlay.Card.Tags.Contains(GunbreakerTags.Continuation) || CombatManager.Instance.IsEnding)
            return;

        Flash();
        await OnContinuation(context, cardPlay.Card);
    }

    protected abstract Task OnContinuation(PlayerChoiceContext context, CardModel card);
}

public sealed class RoyalGuardPower : OnContinuationPower
{
    public override string CustomPackedIconPath => "res://gunbreaker/images/cards/Royal Guard.png";

    protected override Task OnContinuation(PlayerChoiceContext context, CardModel card) =>
        CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
}

public sealed class ContinuationPower : OnContinuationPower
{
    public override string CustomPackedIconPath => "res://gunbreaker/images/cards/Continuation.png";

    protected override async Task OnContinuation(PlayerChoiceContext context, CardModel card)
    {
        await CardPileCmd.Draw(context, Amount, Owner.Player!);
        await PowerCmd.Apply<ContinuationStrengthPower>(context, Owner, Amount, Owner, card);
    }
}

public sealed class ContinuationStrengthPower : CustomTemporaryPowerModel
{
    public override string CustomPackedIconPath => "res://gunbreaker/images/cards/Continuation.png";
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override string CustomBigBetaIconPath => CustomPackedIconPath;

    public override PowerModel InternallyAppliedPower => ModelDb.Power<StrengthPower>();
    public override AbstractModel OriginModel => ModelDb.Card<Continuation>();
    protected override Func<PlayerChoiceContext, Creature, decimal, Creature?, CardModel?, bool, Task> ApplyPowerFunc =>
        PowerCmd.Apply<StrengthPower>;
}
