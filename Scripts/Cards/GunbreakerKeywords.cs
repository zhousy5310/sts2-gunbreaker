using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace gunbreaker.Scripts.Cards;

public static class GunbreakerKeywords
{
    [CustomEnum("COMBO")]
    [KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword Combo;

    [CustomEnum("CONTINUATION")]
    [KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword Continuation;
}
