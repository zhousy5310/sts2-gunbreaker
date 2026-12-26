using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Unlocks;

namespace gunbreaker.Scripts.Characters;

public sealed class GunbreakerCardPool : CustomCardPoolModel
{
    public override string Title => "gunbreaker";
    public override bool IsColorless => false;
    public override Color DeckEntryCardColor => new("488DCE");
    public override Color ShaderColor => new("436FAB");
    public override string EnergyColorName => "ironclad";

    // Shops and rewards need skills, powers and higher rarities. Borrow unlocked
    // options without registering Ironclad cards a second time in the compendium.
    protected override IEnumerable<CardModel> FilterThroughEpochs(
        UnlockState unlockState, IEnumerable<CardModel> cards)
    {
        var placeholders = ModelDb.CardPool<IroncladCardPool>()
            .GetUnlockedCards(unlockState, CardMultiplayerConstraint.None)
            .Where(card => card.Rarity != CardRarity.Basic);
        return cards.Concat(placeholders);
    }
}

public sealed class GunbreakerRelicPool : CustomRelicPoolModel
{
    public override string EnergyColorName => "ironclad";
}

public sealed class GunbreakerPotionPool : CustomPotionPoolModel
{
    public override string EnergyColorName => "ironclad";
}
