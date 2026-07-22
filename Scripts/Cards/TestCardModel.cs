using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;


public abstract class TestCardModel : CustomCardModel
{
    public override string PortraitPath => $"res://gunbreaker/images/cards/{GetType().Name}.png";

    public TestCardModel(int energyCost, CardType type, CardRarity rarity, TargetType targetType, bool shouldShowInCardLibrary) : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }
}