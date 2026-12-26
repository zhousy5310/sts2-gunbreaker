using BaseLib.Abstracts;
using gunbreaker.Scripts.Cards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace gunbreaker.Scripts.Powers;

public sealed class ReloadPower : CustomPowerModel
{
    private const int StacksPerCartridge = 5;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomPackedIconPath => "res://gunbreaker/images/cards/Cartridge Charge.png";
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override string CustomBigBetaIconPath => CustomPackedIconPath;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<CrystalCartridge>()];

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext context, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power != this || amount <= 0 || Amount < StacksPerCartridge ||
            Owner.Player is not { } player || Owner.CombatState is not { } combat || CombatManager.Instance.IsEnding)
            return;

        // Spend all complete groups before generated cards can trigger additional effects.
        int count = Amount / StacksPerCartridge;
        Flash();
        // A nested ModifyAmount down to zero would also make the outer command remove this power.
        if (Amount % StacksPerCartridge == 0)
            await PowerCmd.Remove(this);
        else
            await PowerCmd.ModifyAmount(context, this, -count * StacksPerCartridge, null, null);

        var cartridges = Enumerable.Range(0, count).Select(_ => combat.CreateCard<CrystalCartridge>(player));
        await CardPileCmd.AddGeneratedCardsToCombat(cartridges, PileType.Hand, player);
    }
}
