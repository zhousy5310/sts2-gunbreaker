using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace gunbreaker.Scripts.Cards;

public abstract class ComboCard<TNextCard> : TestCardModel
    where TNextCard : CardModel
{
    public Type NextCard => typeof(TNextCard);

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [.. base.CanonicalKeywords, GunbreakerKeywords.Combo];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, HoverTipFactory.FromCard<TNextCard>()];

    protected ComboCard(
        int energyCost,
        CardType type,
        CardRarity rarity,
        TargetType targetType,
        bool shouldShowInCardLibrary)
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected sealed override async Task OnPlayAfterEffect(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await SelectNextCard(choiceContext);
    }

    private async Task SelectNextCard(PlayerChoiceContext choiceContext)
    {
        List<CardModel> nextCards = PileType.Draw
            .GetPile(Owner)
            .Cards
            .Where(card => card is TNextCard)
            .ToList();

        if (nextCards.Count == 0)
        {
            return;
        }

        CardSelectorPrefs prefs = new(SelectionScreenPrompt, 1);

        TNextCard? selectedCard = (
            await CardSelectCmd.FromSimpleGrid(
                choiceContext,
                nextCards,
                Owner,
                prefs))
            .OfType<TNextCard>()
            .FirstOrDefault();

        if (selectedCard is null)
        {
            return;
        }

        selectedCard.EnergyCost.AddThisTurn(-1);
        await CardPileCmd.Add(selectedCard, PileType.Hand);
    }
}
