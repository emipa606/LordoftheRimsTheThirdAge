using Verse;

namespace TheThirdAge;

public class PlaceWorker_OnTopOfWalls : PlaceWorker
{
    public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map,
        Thing thingToIgnore = null, Thing thing = null)
    {
        foreach (var thingAtLocation in loc.GetThingList(map))
        {
            var def = thingAtLocation.def;
            if (def.building?.isPlaceOverableWall == true || def.IsSmoothed || def.defName.Contains("Wall"))
            {
                return true;
            }
        }

        return "TTA_PlaceWorker_OnTopOfWalls".Translate();
    }
}