using BaseLib.Utils;
using gunbreaker.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace gunbreaker.Scripts.Cards;

[Pool(typeof(TokenCardPool))]
public sealed class CrystalCartridge : TestCardModel
{
    public CrystalCartridge() : base(0, CardType.Skill, CardRarity.Token, TargetType.Self, false) { }

    public override int MaxUpgradeLevel => 0;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(GunbreakerKeywords.BulletConsuming)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<CrystalCartridgePower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }
}
