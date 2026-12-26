using BaseLib.Utils;
using gunbreaker.Scripts.Characters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace gunbreaker.Scripts.Cards;

public abstract class DrawAttack(int cost, int damage, int draw)
    : TestCardModel(cost, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy, true)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(damage, ValueProp.Move), new CardsVar(draw)];

    protected virtual bool DrawConditionMet => true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // Damage can trigger other card plays, so check the previous play first.
        bool shouldDraw = DrawConditionMet;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target!)
            .Execute(choiceContext);

        if (shouldDraw)
            await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}

[Pool(typeof(GunbreakerCardPool))]
public sealed class LightningShot() : DrawAttack(cost: 0, damage: 6, draw: 1)
{
    public override string PortraitPath => "res://gunbreaker/images/cards/Lightning Shot.png";
}

[Pool(typeof(GunbreakerCardPool))]
public sealed class DangerZone() : DrawAttack(cost: 1, damage: 9, draw: 2)
{
    public override string PortraitPath => "res://gunbreaker/images/cards/Danger Zone.png";
    protected override bool ShouldGlowGoldInternal => DrawConditionMet;

    protected override bool DrawConditionMet => IsInCombat && CombatManager.Instance.History.CardPlaysFinished
        .LastOrDefault(entry => entry.CardPlay.Player == Owner)
        ?.CardPlay.Card.Tags.Contains(GunbreakerTags.Continuation) == true;
}
