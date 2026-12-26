using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace gunbreaker.Scripts.Cards;

public abstract class FangComboAttack<TContinuation>(int cost, CardRarity rarity)
    : TestCardModel(cost, CardType.Attack, rarity, TargetType.AnyEnemy, true)
    where TContinuation : FangContinuation
{
    protected override HashSet<CardTag> CanonicalTags => [GunbreakerTags.BulletConsuming];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [GunbreakerKeywords.BulletConsuming];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(9, ValueProp.Move), new PowerVar<WeakPower>(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromCard<TContinuation>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target!;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);

        await PowerCmd.Apply<WeakPower>(choiceContext, target, DynamicVars.Weak.BaseValue, Owner.Creature, this);

        if (CombatState is { } combat)
        {
            var followUp = combat.CreateCard<TContinuation>(Owner);
            await CardPileCmd.AddGeneratedCardToCombat(followUp, PileType.Hand, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars.Weak.UpgradeValueBy(1);
    }
}
