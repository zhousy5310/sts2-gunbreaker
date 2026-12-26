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
public sealed class NoMercy : TestCardModel
{
    public NoMercy() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self, true) { }

    public override string PortraitPath => "res://gunbreaker/images/cards/No Mercy.png";
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<VulnerablePower>(2)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<NoMercyPower>(), HoverTipFactory.FromPower<VulnerablePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var self = Owner.Creature;
        await PowerCmd.Apply<NoMercyPower>(choiceContext, self, 1, self, this);
        await PowerCmd.Apply<VulnerablePower>(choiceContext, self, DynamicVars.Vulnerable.BaseValue, self, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
        DynamicVars.Vulnerable.UpgradeValueBy(-1);
    }
}
