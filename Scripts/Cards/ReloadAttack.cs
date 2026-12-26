using BaseLib.Utils;
using gunbreaker.Scripts.Characters;
using gunbreaker.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace gunbreaker.Scripts.Cards;

public abstract class ReloadAttack(
    int cost, CardRarity rarity, int damage, int reload, TargetType targetType = TargetType.AnyEnemy)
    : TestCardModel(cost, CardType.Attack, rarity, targetType, true)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(damage, ValueProp.Move), new PowerVar<ReloadPower>(reload)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ReloadPower>(), HoverTipFactory.FromCard<CrystalCartridge>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var attack = DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay);
        if (TargetType == TargetType.AllEnemies)
            attack.TargetingAllOpponents(CombatState!);
        else
            attack.Targeting(cardPlay.Target!);

        await attack.Execute(choiceContext);

        await PowerCmd.Apply<ReloadPower>(
            choiceContext, Owner.Creature, DynamicVars[nameof(ReloadPower)].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);
}

[Pool(typeof(GunbreakerCardPool))]
public sealed class KeenEdge() : ReloadAttack(0, CardRarity.Common, damage: 9, reload: 1)
{
    public override string PortraitPath => "res://gunbreaker/images/cards/Keen Edge.png";
}

[Pool(typeof(GunbreakerCardPool))]
public sealed class BrutalShell() : ReloadAttack(1, CardRarity.Common, damage: 7, reload: 2)
{
    public override string PortraitPath => "res://gunbreaker/images/cards/Brutal Shell.png";
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [.. base.CanonicalVars, new BlockVar(7, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await base.OnPlay(choiceContext, cardPlay);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Block.UpgradeValueBy(2);
    }
}

[Pool(typeof(GunbreakerCardPool))]
public sealed class SolidBarrel() : ReloadAttack(2, CardRarity.Uncommon, damage: 7, reload: 4)
{
    public override string PortraitPath => "res://gunbreaker/images/cards/Solid Barrel.png";
    protected override IEnumerable<DynamicVar> CanonicalVars => [.. base.CanonicalVars, new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await base.OnPlay(choiceContext, cardPlay);
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}

[Pool(typeof(GunbreakerCardPool))]
public sealed class DemonSlice() : ReloadAttack(
    1, CardRarity.Common, damage: 7, reload: 2, targetType: TargetType.AllEnemies)
{
    public override string PortraitPath => "res://gunbreaker/images/cards/Demon Slice.png";

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}

[Pool(typeof(GunbreakerCardPool))]
public sealed class DemonSlaughter() : ReloadAttack(
    2, CardRarity.Common, damage: 13, reload: 3, targetType: TargetType.AllEnemies)
{
    public override string PortraitPath => "res://gunbreaker/images/cards/Demon Slaughter.png";
}
