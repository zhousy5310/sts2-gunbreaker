using BaseLib.Utils;
using gunbreaker.Scripts.Characters;
using gunbreaker.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace gunbreaker.Scripts.Cards;

[Pool(typeof(GunbreakerCardPool))]
public sealed class GunbreakerInsignia : TestCardModel
{
    public GunbreakerInsignia() : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self, true) { }

    public override string PortraitPath => "res://gunbreaker/images/cards/Gunbreaker.png";
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<ReloadPower>(5)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ReloadPower>(), HoverTipFactory.FromCard<CrystalCartridge>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<ReloadPower>(
            choiceContext, Owner.Creature, DynamicVars[nameof(ReloadPower)].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars[nameof(ReloadPower)].UpgradeValueBy(3);
}
