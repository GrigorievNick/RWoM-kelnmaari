using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace TorannMagic.Household
{
    /// <summary>
    /// Guards RimWorld's BillUtility.MapBillGivers against non-IBillGiver things tagged as
    /// ThingRequestGroup.PotentialBillGiver (from any mod or legacy def load), returning only
    /// valid IBillGiver instances and logging the exact offending defName and mod once per def.
    /// </summary>
    [HarmonyPatch(typeof(BillUtility), nameof(BillUtility.MapBillGivers))]
    public static class Patch_BillUtility_MapBillGivers
    {
        private static readonly HashSet<string> LoggedOffenders = new HashSet<string>();

        public static bool Prefix(Map map, ref IEnumerable<IBillGiver> __result)
        {
            __result = EnumerateSafe(map);
            return false;
        }

        private static IEnumerable<IBillGiver> EnumerateSafe(Map map)
        {
            if (map?.listerThings == null)
                yield break;

            List<Thing> things = map.listerThings.ThingsInGroup(ThingRequestGroup.PotentialBillGiver);
            if (things == null)
                yield break;

            for (int i = 0; i < things.Count; i++)
            {
                Thing t = things[i];
                if (t == null) continue;
                if (t is IBillGiver billGiver)
                {
                    yield return billGiver;
                }
                else
                {
                    string defName = t.def?.defName ?? "<null def>";
                    if (LoggedOffenders.Add(defName))
                    {
                        string modName = t.def?.modContentPack?.Name ?? "unknown mod";
                        string typeName = t.GetType().FullName ?? "<null type>";
                        Log.Warning($"[RWoM] Skipping non-IBillGiver '{defName}' ({typeName}, mod: {modName}) tagged as PotentialBillGiver.");
                    }
                }
            }
        }
    }
}
