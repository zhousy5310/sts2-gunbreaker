using BaseLib.Abstracts;
using BaseLib.Patches.Hooks;
using gunbreaker.Scripts.Cards;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace gunbreaker.Scripts.Powers;

public sealed class ComboPower : CustomPowerModel
{
    private bool _usedThisTurn;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override string CustomPackedIconPath => "res://gunbreaker/images/powers/Combo.png";
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override string CustomBigBetaIconPath => CustomPackedIconPath;

    public override Task AfterPlayerTurnStartEarly(PlayerChoiceContext context, Player player)
    {
        if (player == Owner.Player)
            _usedThisTurn = false;

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (_usedThisTurn || Owner.Player is not { } player || cardPlay.Card.Owner != player)
            return;

        Type? followUp = cardPlay.Card switch
        {
            KeenEdge => typeof(BrutalShell),
            BrutalShell => typeof(SolidBarrel),
            DemonSlice => typeof(DemonSlaughter),
            DemonSlaughter => typeof(FatedCircle),
            GnashingFang => typeof(SavageClaw),
            SavageClaw => typeof(WickedTalon),
            _ => null
        };
        if (followUp is null || CombatManager.Instance.IsEnding)
            return;

        // A full hand can still receive the discount on a card already in it.
        var hand = PileType.Hand.GetPile(player);
        var draw = PileType.Draw.GetPile(player);
        bool hasRoom = hand.Cards.Count < MaxHandSizePatch.GetMaxHandSize(player, CardPile.MaxCardsInHand);
        var choices = (hasRoom ? draw.Cards.Concat(hand.Cards) : hand.Cards)
            .Where(card => card.GetType() == followUp)
            .ToList();
        if (choices.Count == 0)
            return;

        var selected = choices[0];
        if (choices.Count > 1)
        {
            var prompt = new LocString("powers", Id.Entry + ".selectionScreenPrompt");
            var selection = await CardSelectCmd.FromSimpleGrid(
                context, choices, player, new CardSelectorPrefs(prompt, 1));
            if (selection.FirstOrDefault() is not { } choice)
                return;
            selected = choice;
        }

        // Reserve this turn's trigger before moving the card can fire more hooks.
        _usedThisTurn = true;
        if (draw.Cards.Contains(selected))
            await CardPileCmd.Add(selected, PileType.Hand);

        if (!hand.Cards.Contains(selected))
        {
            _usedThisTurn = false;
            return;
        }

        selected.EnergyCost.AddThisTurn(-1);
        Flash();
    }
}
