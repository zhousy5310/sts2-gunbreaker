using BaseLib.Abstracts;
using gunbreaker.Scripts.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace gunbreaker.Scripts.Powers;

public sealed class CrystalCartridgePower : CustomPowerModel
{
    private const int Discount = 2;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomPackedIconPath => "res://gunbreaker/images/powers/CrystalCartridge.png";
    public override string CustomBigIconPath => "res://gunbreaker/images/cards/CrystalCartridge.png";
    public override string CustomBigBetaIconPath => CustomBigIconPath;

    private bool AppliesTo(CardModel card) =>
        Amount > 0 && card.Owner?.Creature == Owner &&
        card.Pile?.Type is PileType.Hand or PileType.Play &&
        card.Tags.Contains(GunbreakerTags.BulletConsuming);

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (originalCost <= 0 || !AppliesTo(card))
            return false;

        modifiedCost = Math.Max(0, originalCost - Discount);
        return true;
    }

    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        // Replays share the original payment. Each cartridge covers one play.
        if (!cardPlay.IsFirstInSeries || !AppliesTo(cardPlay.Card))
            return;

        Flash();
        await PowerCmd.Decrement(this);
    }
}
