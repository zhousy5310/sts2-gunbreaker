using BaseLib.Utils;
using gunbreaker.Scripts.Characters;
using gunbreaker.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace gunbreaker.Scripts.Cards;

[Pool(typeof(GunbreakerCardPool))]
public sealed class ComboCard : TestCardModel
{
    public ComboCard() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self, true) { }

    public override string PortraitPath => "res://gunbreaker/images/cards/Melee Mastery.png";

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ComboPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!Owner.Creature.HasPower<ComboPower>())
            await PowerCmd.Apply<ComboPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
