using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace gunbreaker.Scripts.Cards;

[Pool(typeof(TokenCardPool))]
public sealed class FatedBrand : TestCardModel
{
    public FatedBrand() : base(0, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy, false) { }

    public override string PortraitPath => "res://gunbreaker/images/cards/Fated Brand.png";
    public override bool GainsBlock => true;
    protected override HashSet<CardTag> CanonicalTags => [GunbreakerTags.Continuation];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(5, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var attack = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target!)
            .Execute(choiceContext);

        // Match Fisticuffs: blocked and overkill damage both contribute to Block.
        var block = attack.Results.Sum(hits => hits.Sum(hit => hit.TotalDamage + hit.OverkillDamage));
        await CreatureCmd.GainBlock(Owner.Creature, block, ValueProp.Move, cardPlay);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);
}
