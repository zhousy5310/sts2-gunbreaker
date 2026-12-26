using BaseLib.Abstracts;
using Godot;
using gunbreaker.Scripts.Cards;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using gunbreaker.Scripts.Relics;

namespace gunbreaker.Scripts.Characters;

public sealed class GunbreakerCharacter : PlaceholderCharacterModel
{
    private const string JobIcon = "res://Gunbreaker.png";

    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 80;
    public override Color NameColor => new("89CDF5");
    public override Color MapDrawingColor => new("488DCE");
    public override Color EnergyLabelOutlineColor => new("172C52");
    public override Color RemoteTargetingLineColor => NameColor;
    public override Color RemoteTargetingLineOutline => EnergyLabelOutlineColor;

    // BaseLib supplies the remaining scenes and sounds until we have custom ones.
    public override string CustomCharacterSelectIconPath => JobIcon;
    public override string CustomCharacterSelectLockedIconPath => JobIcon;
    public override string CustomIconTexturePath => JobIcon;
    public override string CustomIconPath => "res://gunbreaker/scenes/gunbreaker_icon.tscn";
    public override string CustomMapMarkerPath => JobIcon;

    public override CardPoolModel CardPool => ModelDb.CardPool<GunbreakerCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<GunbreakerRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<GunbreakerPotionPool>();

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<GunbreakerStrike>(),
        ModelDb.Card<GunbreakerStrike>(),
        ModelDb.Card<GunbreakerStrike>(),
        ModelDb.Card<GunbreakerStrike>(),
        ModelDb.Card<GunbreakerDefend>(),
        ModelDb.Card<GunbreakerDefend>(),
        ModelDb.Card<GunbreakerDefend>(),
        ModelDb.Card<GunbreakerDefend>(),
        ModelDb.Card<GunbreakerInsignia>(),
        ModelDb.Card<BurstStrike>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics => [ModelDb.Relic<SoulCrystal>()];
}
