using RimWorld.SketchGen;
using Verse;

namespace TROM.Sketches;

internal class SketchResolver_Courtyard : SketchResolver
{
    protected override bool CanResolveInt(SketchResolveParams parms)
    {
        return true;
    }

    protected override void ResolveInt(SketchResolveParams parms)
    {
        var custom = parms.GetCustom<bool>("alleywayDone");
        var num = Rand.Range(0, 100);
        if (custom)
        {
            switch (num)
            {
                case <= 50:
                    TROMSketchResolverDefOf.CourtyardGarage.Resolve(parms);
                    break;
                case <= 70:
                    TROMSketchResolverDefOf.CourtyardGarden.Resolve(parms);
                    break;
            }
        }
        else if (num <= 20)
        {
            TROMSketchResolverDefOf.CourtyardGarden.Resolve(parms);
        }

        TROMSketchResolverDefOf.PlaceFilth.Resolve(parms);
        TROMSketchResolverDefOf.PlaceDamage.Resolve(parms);
    }
}