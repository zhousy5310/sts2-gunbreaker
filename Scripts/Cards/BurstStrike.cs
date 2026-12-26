using BaseLib.Utils;
using gunbreaker.Scripts.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace gunbreaker.Scripts.Cards;

[Pool(typeof(GunbreakerCardPool))]
public class BurstStrike : TestCardModel
{
    public BurstStrike() : base(2, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy, true) { }

    protected override HashSet<CardTag> CanonicalTags => [GunbreakerTags.BulletConsuming];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [GunbreakerKeywords.BulletConsuming];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(12, ValueProp.Move)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Hypervelocity>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target!)
            .Execute(choiceContext);

        if (CombatState is { } combat)
        {
            var followUp = combat.CreateCard<Hypervelocity>(Owner);
            await CardPileCmd.AddGeneratedCardToCombat(followUp, PileType.Hand, Owner);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4);
}
