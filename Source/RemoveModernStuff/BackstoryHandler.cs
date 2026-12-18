using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using Verse;

namespace TheThirdAge;

/// <summary>
///     Filtered backstories file already added.
///     string[] filteredWords = {"world", "planet",
///     "universe", "research", "space", "galaxy",
///     "genetic", "communications", "gun", "ceti", "tech", "machine",
///     "addiction"};
/// </summary>
public static class BackstoryHandler
{
    public static void RemoveIncompatibleBackstories(StringBuilder DebugString)
    {
        if (!ModStuff.Settings.LimitTechnology)
        {
            return;
        }

        var incompatibleStories = GetIncompatibleBackstories();
        var backstoriesToRemove =
            DefDatabase<BackstoryDef>.AllDefs.Where(def => incompatibleStories.Contains(def.defName));

        RemoveModernStuff.RemoveStuffFromDatabase(typeof(DefDatabase<BackstoryDef>), backstoriesToRemove);
    }

    private static IEnumerable<string> GetIncompatibleBackstories()
    {
        if (!Translator.TryGetTranslatedStringsForFile("Static/IncompatibleBackstories", out var list))
        {
            yield break;
        }

        foreach (var item in list)
        {
            yield return item;
        }
    }

    public static string GetIdentifier(string s)
    {
        return RemoveNumbers(s);
    }

    private static string RemoveNumbers(string s)
    {
        var result = new StringBuilder();
        foreach (var value in s.Where(char.IsLetter))
        {
            result.Append(value);
        }

        return result.ToString();
    }
}