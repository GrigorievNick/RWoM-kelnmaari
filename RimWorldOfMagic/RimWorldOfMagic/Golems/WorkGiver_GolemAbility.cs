using System.Collections.Generic;
using System.Runtime.CompilerServices;
using RimWorld;
using TorannMagic.TMDefs;
using Verse;
using Verse.AI;

namespace TorannMagic.Golems
{
    // Names the golem ability job a WorkGiver_GolemAbility gives
    public class GolemAbilityWorkExtension : DefModExtension
    {
        public JobDef jobDef;
    }

    // Golem-only work giver: the ability is the "how", its work type is the "when and whether".
    // Skipped unless the golem has the matching ability upgrade installed and the work type allowed for it.
    public class WorkGiver_GolemAbility : WorkGiver_Scanner
    {
        private static readonly List<Thing> NoThings = new List<Thing>();

        private JobDef cachedJobDef;
        private bool jobDefResolved;

        public JobDef AbilityJobDef
        {
            get
            {
                if (!jobDefResolved)
                {
                    cachedJobDef = def?.GetModExtension<GolemAbilityWorkExtension>()?.jobDef;
                    jobDefResolved = true;
                }
                return cachedJobDef;
            }
        }

        public override PathEndMode PathEndMode => PathEndMode.Touch;

        public override bool Prioritized => false;

        public override bool ShouldSkip(Pawn pawn, bool forced = false)
        {
            return GolemAbilityWork.UsableUpgrade(pawn, def?.workType, AbilityJobDef) == null;
        }

        public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
        {
            JobDef jobDef = AbilityJobDef;
            if (jobDef == null || GolemAbilityWork.WasEmptyThisTick(pawn, jobDef)) return NoThings;
            return GolemAbilityWorker.PotentialAvailableWorkThingsForJob(pawn, jobDef) ?? NoThings;
        }

        public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            if (t == null || !t.Spawned || t.Map != pawn.Map || t.IsForbidden(pawn)) return false;
            return pawn.CanReserve(t, 1, -1, null, forced);
        }

        public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            JobDef jobDef = AbilityJobDef;
            return jobDef == null ? null : JobMaker.MakeJob(jobDef, t);
        }
    }

    public static class GolemAbilityWork
    {
        private sealed class EmptyTickMemo
        {
            public int tick = -1;
            public readonly HashSet<JobDef> emptyJobs = new HashSet<JobDef>();
        }

        private static readonly ConditionalWeakTable<Pawn, EmptyTickMemo> emptyMemos = new ConditionalWeakTable<Pawn, EmptyTickMemo>();
        private static List<WorkGiver_GolemAbility> givers;

        // Avoids scanning designations twice in the same tick when JobGiver_GolemJobs finds no target and JobGiver_Work runs right after
        public static void MarkEmptyThisTick(Pawn pawn, JobDef jobDef)
        {
            if (pawn == null || jobDef == null || Find.TickManager == null) return;
            int now = Find.TickManager.TicksGame;
            EmptyTickMemo memo = emptyMemos.GetOrCreateValue(pawn);
            if (memo.tick != now)
            {
                memo.tick = now;
                memo.emptyJobs.Clear();
            }
            memo.emptyJobs.Add(jobDef);
        }

        public static bool WasEmptyThisTick(Pawn pawn, JobDef jobDef)
        {
            if (pawn == null || jobDef == null || Find.TickManager == null) return false;
            if (!emptyMemos.TryGetValue(pawn, out EmptyTickMemo memo)) return false;
            return memo.tick == Find.TickManager.TicksGame && memo.emptyJobs.Contains(jobDef);
        }

        // All golem ability work givers, highest priorityInType first; resolved once after defs load
        public static List<WorkGiver_GolemAbility> Givers
        {
            get
            {
                if (givers == null)
                {
                    var list = new List<WorkGiver_GolemAbility>();
                    List<WorkGiverDef> defs = DefDatabase<WorkGiverDef>.AllDefsListForReading;
                    for (int i = 0; i < defs.Count; i++)
                    {
                        if (defs[i].giverClass != null && typeof(WorkGiver_GolemAbility).IsAssignableFrom(defs[i].giverClass) && defs[i].Worker is WorkGiver_GolemAbility w)
                        {
                            list.Add(w);
                        }
                    }
                    list.SortByDescending(w => w.def.priorityInType);
                    givers = list;
                }
                return givers;
            }
        }

        public static void ResetCache() => givers = null;

        public static TM_GolemUpgrade InstalledUpgrade(List<TM_GolemUpgrade> upgrades, JobDef jobDef)
        {
            if (upgrades == null || jobDef == null) return null;
            for (int i = 0; i < upgrades.Count; i++)
            {
                TM_GolemUpgrade gu = upgrades[i];
                if (gu?.golemUpgradeDef?.ability != null && gu.currentLevel > 0 && gu.golemUpgradeDef.ability.jobDef == jobDef)
                {
                    return gu;
                }
            }
            return null;
        }

        // The golem's work-type entry that governs this ability work; null when the golem def has none (legacy defs)
        public static TM_GolemDef.GolemWorkTypes WorkEntry(TM_GolemDef golemDef, WorkTypeDef workType, TM_GolemUpgradeDef upgradeDef)
        {
            List<TM_GolemDef.GolemWorkTypes> entries = golemDef?.golemWorkTypes;
            if (entries == null || workType == null) return null;
            TM_GolemDef.GolemWorkTypes fallback = null;
            for (int i = 0; i < entries.Count; i++)
            {
                TM_GolemDef.GolemWorkTypes gwt = entries[i];
                if (gwt == null || gwt.workTypeDef != workType) continue;
                if (gwt.golemUpgradeDef == upgradeDef) return gwt;
                if (fallback == null) fallback = gwt;
            }
            return fallback;
        }

        // Whether this upgrade may do the work type's ability work. Golem defs without an entry for the work type keep
        // the old behaviour (the ability works whenever it is installed). On/off is the golem's own work setting (PawnWorkPriority).
        public static bool WorkAllowed(TM_GolemDef golemDef, List<TM_GolemUpgrade> upgrades, WorkTypeDef workType, TM_GolemUpgrade upgrade)
        {
            if (upgrade == null || upgrade.currentLevel <= 0) return false;
            return WorkAllowed(upgrades, WorkEntry(golemDef, workType, upgrade.golemUpgradeDef), upgrade);
        }

        private static bool WorkAllowed(List<TM_GolemUpgrade> upgrades, TM_GolemDef.GolemWorkTypes gwt, TM_GolemUpgrade upgrade)
        {
            if (gwt == null) return true;
            // An ability-work entry names the upgrade whose ability does this work; other abilities don't do it
            if (gwt.abilityWork && gwt.golemUpgradeDef != null) return gwt.golemUpgradeDef == upgrade.golemUpgradeDef;
            if (gwt.requiresUpgrade && gwt.golemUpgradeDef != null && gwt.golemUpgradeDef != upgrade.golemUpgradeDef)
            {
                for (int i = 0; i < upgrades.Count; i++)
                {
                    if (upgrades[i]?.golemUpgradeDef == gwt.golemUpgradeDef && upgrades[i].currentLevel > 0) return true;
                }
                return false;
            }
            return true;
        }

        // Installed, allowed and affordable ability upgrade for this work, or null
        public static TM_GolemUpgrade UsableUpgrade(Pawn pawn, WorkTypeDef workType, JobDef jobDef)
        {
            return TryGetUsable(pawn, null, workType, jobDef, out TM_GolemUpgrade gu, out _) ? gu : null;
        }

        // Single-lookup variant for JobGiver_GolemJobs: resolves WorkEntry and priority once per giver
        public static bool TryGetUsable(Pawn pawn, TM_GolemDef knownDef, WorkTypeDef workType, JobDef jobDef, out TM_GolemUpgrade upgrade, out int priority)
        {
            upgrade = null;
            priority = 3;
            if (jobDef == null || !(pawn is TMPawnGolem pg)) return false;
            CompGolem cg = pg.Golem;
            if (cg?.Golem == null || cg.shouldDespawn) return false;
            List<TM_GolemUpgrade> upgrades = cg.Golem.upgrades;
            TM_GolemUpgrade gu = InstalledUpgrade(upgrades, jobDef);
            if (gu == null) return false;
            TM_GolemDef golemDef = cg.Golem.golemDef ?? knownDef ?? pg.GolemDef;
            TM_GolemDef.GolemWorkTypes gwt = WorkEntry(golemDef, workType, gu.golemUpgradeDef);
            if (!WorkAllowed(upgrades, gwt, gu)) return false;
            // Listed ability work runs only while the golem's own work setting has its work type on (Work tab, Abilities window)
            if (gwt != null)
            {
                int pawnPriority = PawnWorkPriority(pg, workType);
                if (pawnPriority <= 0) return false;
                priority = pawnPriority;
            }
            Need_GolemEnergy energy = pg.needs?.TryGetNeed(TorannMagicDefOf.TM_GolemEnergy) as Need_GolemEnergy;
            if (energy == null || energy.CurCategory == GolemEnergyCategory.Critical) return false;
            if (energy.CurLevel < energy.ActualNeedCost(gu.golemUpgradeDef.ability.needCost)) return false;
            upgrade = gu;
            return true;
        }

        // The golem's own priority for the work type (0 = off), as normal work scheduling reads it
        public static int PawnWorkPriority(Pawn pawn, WorkTypeDef workType)
        {
            Pawn_WorkSettings ws = pawn?.workSettings;
            if (ws == null || workType == null || !ws.EverWork) return 0;
            return ws.GetPriority(workType);
        }

        // Priority this work runs at (lower runs first): the golem's work setting; legacy defs without an entry use 3
        public static int WorkPriority(Pawn pawn, TM_GolemDef golemDef, WorkTypeDef workType, TM_GolemUpgradeDef upgradeDef)
        {
            if (WorkEntry(golemDef, workType, upgradeDef) == null) return 3;
            int priority = PawnWorkPriority(pawn, workType);
            return priority <= 0 ? 3 : priority;
        }

        public static void ApplyWorkPriorities(Pawn_WorkSettings workSettings, TM_GolemDef golemDef,
            List<TM_GolemUpgrade> upgrades, bool preserveExistingPriorities)
        {
            if (workSettings == null) return;

            Extended.GolemWorkFix.EnsureTableSize(workSettings);

            if (!preserveExistingPriorities)
            {
                foreach (WorkTypeDef workType in DefDatabase<WorkTypeDef>.AllDefs)
                {
                    workSettings.SetPriority(workType, 0);
                }
            }

            if (golemDef?.golemWorkTypes == null) return;

            foreach (TM_GolemDef.GolemWorkTypes workType in golemDef.golemWorkTypes)
            {
                ApplyWorkPriority(workSettings, workType, upgrades, preserveExistingPriorities);
            }
        }

        public static void ApplyWorkPriority(Pawn_WorkSettings workSettings, TM_GolemDef.GolemWorkTypes workType,
            List<TM_GolemUpgrade> upgrades, bool preserveExistingPriority)
        {
            if (workSettings == null || workType?.workTypeDef == null) return;

            bool upgradeAvailable = !workType.requiresUpgrade
                || (upgrades != null && Installed(upgrades, workType.golemUpgradeDef));
            if (!workType.enabled || !upgradeAvailable)
            {
                workSettings.SetPriority(workType.workTypeDef, 0);
            }
            else if (!preserveExistingPriority)
            {
                workSettings.SetPriority(workType.workTypeDef, workType.priority);
            }
        }

        // Golems saved before their def listed this ability work have its work type off in their saved work settings.
        // Turn it on once for installed upgrades, as golem activation does. False while the golem isn't set up yet.
        public static bool EnableListedAbilityWork(TMPawnGolem pg)
        {
            TM_Golem golem = pg?.Golem?.Golem;
            TM_GolemDef def = golem?.golemDef ?? pg?.GolemDef;
            Pawn_WorkSettings ws = pg?.workSettings;
            if (def == null || golem?.upgrades == null || ws == null || !ws.EverWork) return false;
            if (def.golemWorkTypes == null) return true;
            Extended.GolemWorkFix.EnsureTableSize(ws);
            for (int i = 0; i < def.golemWorkTypes.Count; i++)
            {
                TM_GolemDef.GolemWorkTypes gwt = def.golemWorkTypes[i];
                if (gwt == null || !gwt.abilityWork || !gwt.enabled || gwt.workTypeDef == null || gwt.priority <= 0) continue;
                if (gwt.golemUpgradeDef != null && !Installed(golem.upgrades, gwt.golemUpgradeDef)) continue;
                if (ws.GetPriority(gwt.workTypeDef) > 0) continue;
                ws.SetPriority(gwt.workTypeDef, gwt.priority);
            }
            return true;
        }

        private static bool Installed(List<TM_GolemUpgrade> upgrades, TM_GolemUpgradeDef upgradeDef)
        {
            for (int i = 0; i < upgrades.Count; i++)
            {
                if (upgrades[i]?.golemUpgradeDef == upgradeDef && upgrades[i].currentLevel > 0) return true;
            }
            return false;
        }

        public static bool IsAbilityWorkType(TM_GolemDef golemDef, WorkTypeDef workType)
        {
            List<TM_GolemDef.GolemWorkTypes> entries = golemDef?.golemWorkTypes;
            if (entries == null || workType == null) return false;
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i] != null && entries[i].abilityWork && entries[i].workTypeDef == workType) return true;
            }
            return false;
        }

        // Drops the vanilla givers of ability-only work types, so the golem never hand-mines or sows them
        public static void RemoveNonAbilityGivers(TM_GolemDef golemDef, List<WorkGiver> list)
        {
            if (list == null || list.Count == 0 || golemDef?.golemWorkTypes == null) return;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                WorkGiver wg = list[i];
                if (wg is WorkGiver_GolemAbility) continue;
                if (IsAbilityWorkType(golemDef, wg?.def?.workType)) list.RemoveAt(i);
            }
        }
    }
}
