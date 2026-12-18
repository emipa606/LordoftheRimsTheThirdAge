using RimWorld;
using Verse;

namespace TheThirdAge;

public class ThirdAgeBackstoryDef : BackstoryDef
{
    public override void ResolveReferences()
    {
        identifier = defName;
        base.ResolveReferences();

        if (bodyTypeGlobal == null && bodyTypeFemale == null && bodyTypeMale == null)
        {
            bodyTypeGlobal = DefDatabase<BodyTypeDef>.GetRandom();
        }
    }
}