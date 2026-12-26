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
public sealed class FatedCircle : TestCardModel
{
    public FatedCircle() : base(3, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies, true) { }

    public override string PortraitPath => "res://gunbreaker/images/cards/Fated Circle.png";
    protected override HashSet<CardTag> CanonicalTags => [GunbreakerTags.BulletConsuming];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [GunbreakerKeywords.BulletConsuming];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(0),
        new ExtraDamageVar(1),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier(static (card, _) =>
            PileType.Exhaust.GetPile(card.Owner).Cards.Count(c => c.Tags.Contains(GunbreakerTags.Continuation)))
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<FatedBrand>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combat = CombatState!;
        await DamageCmd.Attack(DynamicVars.CalculatedDamage)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(combat)
            .Execute(choiceContext);

        var followUp = combat.CreateCard<FatedBrand>(Owner);
        await CardPileCmd.AddGeneratedCardToCombat(followUp, PileType.Hand, Owner);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
