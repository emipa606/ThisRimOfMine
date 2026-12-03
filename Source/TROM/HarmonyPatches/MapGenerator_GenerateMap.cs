using System;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace TROM.HarmonyPatches;

[HarmonyPatch(typeof(MapGenerator), "GenerateMap")]
internal static class MapGenerator_GenerateMap
{
    public static bool Prefix(MapParent parent, ref MapGeneratorDef mapGenerator)
    {
        try
        {
            if (parent.Biome == TROMBiomeDefOf.CityOutskirts || parent.Biome == TROMBiomeDefOf.CityCentral)
            {
                mapGenerator = TROMDef.TROMBase_Player;
            }

            return true;
        }
        catch (Exception ex)
        {
            Log.Warning($"TROM: Something went wrong @PATCH_GenerateMap: {ex}");
            return true;
        }
    }

    public static void Postfix(MapParent parent, ref Map __result)
    {
        try
        {
            if (parent.Biome != TROMBiomeDefOf.CityOutskirts && parent.Biome != TROMBiomeDefOf.CityCentral)
            {
                return;
            }

            foreach (var thing in __result.listerThings.AllThings)
            {
                if (thing is not Building_Storage storage)
                {
                    continue;
                }

                storage.settings.filter.SetDisallowAll();
            }
        }
        catch (Exception ex)
        {
            Log.Warning($"TROM: Something went wrong @PATCH_GenerateMap: {ex}");
        }
    }
}