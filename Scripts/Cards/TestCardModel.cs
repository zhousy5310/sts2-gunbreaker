using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace gunbreaker.Scripts.Cards;

public abstract class TestCardModel : CustomCardModel
{
    protected TestCardModel(int energyCost, CardType type, CardRarity rarity, TargetType targetType, bool shouldShowInCardLibrary)
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    public override string PortraitPath => $"res://gunbreaker/images/cards/{GetType().Name}.png";
}
