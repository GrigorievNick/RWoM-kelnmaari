using System;
using System.Reflection;
using HarmonyLib;
using TorannMagic.Golems;
using Verse;
using Verse.AI;

namespace TorannMagic.Golems.Extended
{
    // The workstation ticks its contents, so a dormant golem kept running its job AI off-map
    // ("started 10 jobs in 10 ticks"). Skip only its job tracker; health still ticks.
    public static class DormantGolemAI
    {
        private static readonly object PatchLock = new object();
        private static Harmony dynamicHarmony;
        private static bool patched;

        public static void EnsurePatched()
        {
            if (patched) return;
            lock (PatchLock)
            {
                if (patched) return;
                try
                {
                    dynamicHarmony ??= new Harmony("rimworld.torann.tmagic.golems.dormantai");
                    var prefix = new HarmonyMethod(AccessTools.Method(typeof(DormantGolemAI), nameof(JobTick_Prefix)));
                    PatchIfMissing(dynamicHarmony, AccessTools.Method(typeof(Pawn_JobTracker), "JobTrackerTick"), prefix);
                    PatchIfMissing(dynamicHarmony, AccessTools.Method(typeof(Pawn_JobTracker), "JobTrackerTickInterval"), prefix);
                    patched = true;
                }
                catch (Exception e)
                {
                    GolemLog.ErrorOnce("patch-dormant-golem-ai", "Could not apply sleeping golem AI guard; vanilla behaviour kept.", e);
                }
            }
        }

        private static void PatchIfMissing(Harmony harmony, MethodInfo target, HarmonyMethod prefix)
        {
            if (target == null || prefix?.method == null) return;
            var info = Harmony.GetPatchInfo(target);
            if (info?.Prefixes != null)
            {
                for (int i = 0; i < info.Prefixes.Count; i++)
                    if (info.Prefixes[i].PatchMethod == prefix.method) return;
            }
            harmony.Patch(target, prefix: prefix);
        }

        public static bool IsAsleepInWorkstation(Pawn p)
        {
            if (!(p is TMPawnGolem) || p.Spawned) return false;
            IThingHolder h = p.ParentHolder;
            return h is Building_TMGolemBase || (h as ThingOwner)?.Owner is Building_TMGolemBase;
        }

        public static bool JobTick_Prefix(Pawn ___pawn)
        {
            try { return !IsAsleepInWorkstation(___pawn); }
            catch (Exception e)
            {
                GolemLog.ErrorOnce("dormant-golem-ai", "Sleeping golem AI guard failed; vanilla behaviour kept.", e);
                return true;
            }
        }
    }
}
