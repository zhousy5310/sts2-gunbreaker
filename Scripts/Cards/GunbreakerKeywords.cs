using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace gunbreaker.Scripts.Cards;

public static class GunbreakerKeywords
{
    [CustomEnum("BULLET_CONSUMING")]
    [KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword BulletConsuming;
}
