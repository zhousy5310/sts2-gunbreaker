using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Rooms;

namespace gunbreaker.Scripts.Cards;

public abstract class TestCardModel : CustomCardModel
{
    public override string PortraitPath => $"res://gunbreaker/images/cards/{GetType().Name}.png";

    protected virtual bool GeneratesContinuation => false;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        GeneratesContinuation
            ? [GunbreakerKeywords.Continuation]
            : [];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        GeneratesContinuation
            ? [HoverTipFactory.FromCard<Continuation>()]
            : [];

    public TestCardModel(int energyCost, CardType type, CardRarity rarity, TargetType targetType, bool shouldShowInCardLibrary) : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected sealed override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await OnPlayEffect(choiceContext, cardPlay);

        if (GeneratesContinuation)
        {
            await AddContinuationToHand();
        }

        await OnPlayAfterEffect(choiceContext, cardPlay);
    }

    protected abstract Task OnPlayEffect(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay);

    protected virtual Task OnPlayAfterEffect(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        return Task.CompletedTask;
    }

    private async Task AddContinuationToHand()
    {
        var combatRoom = Owner.RunState.CurrentRoom as CombatRoom
            ?? throw new InvalidOperationException(
                $"{GetType().Name} can only generate Continuation in combat.");
        var continuation = combatRoom.CombatState.CreateCard<Continuation>(Owner);

        await CardPileCmd.AddGeneratedCardToCombat(
            continuation,
            PileType.Hand,
            Owner);
    }
}
