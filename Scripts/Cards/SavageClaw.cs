using BaseLib.Utils;
using gunbreaker.Scripts.Characters;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace gunbreaker.Scripts.Cards;

[Pool(typeof(GunbreakerCardPool))]
public sealed class SavageClaw() : FangComboAttack<AbdomenTear>(1, CardRarity.Common)
{
}
