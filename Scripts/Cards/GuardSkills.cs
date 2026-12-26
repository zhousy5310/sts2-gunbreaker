using BaseLib.Utils;
using gunbreaker.Scripts.Characters;
using gunbreaker.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace gunbreaker.Scripts.Cards;

[Pool(typeof(GunbreakerCardPool))]
public sealed class Rampart() : ReloadGuard(1, CardRarity.Common, block: 8, reload: 2)
{
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(2);
        DynamicVars[nameof(ReloadPower)].UpgradeValueBy(1);
    }
}

[Pool(typeof(GunbreakerCardPool))]
public sealed class HeartOfLight : TestCardModel
{
    public HeartOfLight() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AllAllies, true) { }

    public override string PortraitPath => "res://gunbreaker/images/cards/Heart of Light.png";
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    public override int MaxUpgradeLevel => 0;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<PlatingPower>(3)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<PlatingPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<PlatingPower>(
            choiceContext, CombatState!.PlayerCreatures.Where(c => c.IsAlive),
            DynamicVars[nameof(PlatingPower)].BaseValue, Owner.Creature, this);
    }
}
