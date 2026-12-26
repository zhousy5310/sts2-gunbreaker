using BaseLib.Utils;
using gunbreaker.Scripts.Characters;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace gunbreaker.Scripts.Cards;

[Pool(typeof(GunbreakerCardPool))]
public sealed class WickedTalon() : FangComboAttack<EyeGouge>(2, CardRarity.Uncommon)
{
}
