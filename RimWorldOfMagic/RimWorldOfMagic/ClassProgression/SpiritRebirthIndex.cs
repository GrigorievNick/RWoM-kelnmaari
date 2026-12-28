using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace TorannMagic.ClassProgression
{
    /// <summary>
    /// Zero-save-schema superset index of pawns carrying SpiritRebirth state in the active Game.
    /// Exists solely to let per-pawn Tick/TickInterval patches and CompTick skip non-spirit pawns
    /// (including all world pawns, animals, and golems) in O(1) without touching AllComps or
    /// ConditionalWeakTable. Callers still verify authoritative CompClassProgression.SpiritRebirth.
    /// </summary>
    internal static class SpiritRebirthIndex
    {
        private static Game trackedGame;
        private static readonly HashSet<int> markedIds = new HashSet<int>();
        private static readonly object PatchLock = new object();
        private static Harmony dynamicPendingHarmony;
        private static bool pendingPatchesApplied;
        private static Harmony dynamicWorkHarmony;
        private static bool workPatchApplied;

        private static bool HasPrefix(System.Reflection.MethodBase target, System.Reflection.MethodInfo prefix)
        {
            var info = target != null ? Harmony.GetPatchInfo(target) : null;
            if (info?.Prefixes == null) return false;
            for (int i = 0; i < info.Prefixes.Count; i++)
                if (info.Prefixes[i].PatchMethod == prefix) return true;
            return false;
        }

        internal static void EnsurePendingAccountingPatches()
        {
            if (!ClassProgressionFeature.Enabled || pendingPatchesApplied) return;
            lock (PatchLock)
            {
                if (!ClassProgressionFeature.Enabled || pendingPatchesApplied) return;
                dynamicPendingHarmony ??= new Harmony("rimworld.torann.tmagic.dynamic.spiritpending");
                var tickMethod = AccessTools.Method(typeof(Pawn), "Tick");
                var tickPrefix = AccessTools.Method(typeof(SpiritRebirthPendingTickPatch), "Prefix");
                if (!HasPrefix(tickMethod, tickPrefix))
                    dynamicPendingHarmony.CreateClassProcessor(typeof(SpiritRebirthPendingTickPatch)).Patch();

                var intervalMethod = AccessTools.Method(typeof(Pawn), "TickInterval");
                var intervalPrefix = AccessTools.Method(typeof(SpiritRebirthPendingIntervalPatch), "Prefix");
                if (!HasPrefix(intervalMethod, intervalPrefix))
                    dynamicPendingHarmony.CreateClassProcessor(typeof(SpiritRebirthPendingIntervalPatch)).Patch();

                pendingPatchesApplied = true;
            }
        }

        internal static void EnsureWorkDriverPatch()
        {
            if (!ClassProgressionFeature.Enabled || workPatchApplied) return;
            lock (PatchLock)
            {
                if (!ClassProgressionFeature.Enabled || workPatchApplied) return;
                dynamicWorkHarmony ??= new Harmony("rimworld.torann.tmagic.dynamic.spiritwork");
                var driverTick = AccessTools.Method(typeof(Verse.AI.JobDriver), nameof(Verse.AI.JobDriver.DriverTick));
                var driverPrefix = AccessTools.Method(typeof(SpiritWorkDriverPatch), "Prefix");
                if (!HasPrefix(driverTick, driverPrefix))
                    dynamicWorkHarmony.CreateClassProcessor(typeof(SpiritWorkDriverPatch)).Patch();

                workPatchApplied = true;
            }
        }

        private static void UnpatchAllDynamic()
        {
            if (!pendingPatchesApplied && !workPatchApplied) return;
            lock (PatchLock)
            {
                if (pendingPatchesApplied && dynamicPendingHarmony != null)
                {
                    dynamicPendingHarmony.UnpatchAll(dynamicPendingHarmony.Id);
                    pendingPatchesApplied = false;
                }
                if (workPatchApplied && dynamicWorkHarmony != null)
                {
                    dynamicWorkHarmony.UnpatchAll(dynamicWorkHarmony.Id);
                    workPatchApplied = false;
                }
            }
        }

        private static void SyncGame()
        {
            Game current = Current.Game;
            if (!ReferenceEquals(current, trackedGame))
            {
                trackedGame = current;
                markedIds.Clear();
                UnpatchAllDynamic();
            }
        }

        internal static void Register(Pawn pawn)
        {
            if (pawn == null) return;
            SyncGame();
            markedIds.Add(pawn.thingIDNumber);
            if (!ClassProgressionFeature.Enabled) return;
            if (SpiritRebirthFormPolicy.IsSpawnedEthereal(pawn))
                EnsureWorkDriverPatch();
            if (SpiritRebirthRitualTransaction.IsPendingAccountingOwner(pawn)
                || MapComponent_SpiritCollapse.IsPendingAccountingOwner(pawn))
                EnsurePendingAccountingPatches();
        }

        internal static bool HasAny()
        {
            SyncGame();
            return markedIds.Count > 0;
        }

        internal static bool IsMaybeMarked(Pawn pawn)
        {
            if (pawn == null) return false;
            SyncGame();
            return markedIds.Count > 0 && markedIds.Contains(pawn.thingIDNumber);
        }

        /// <summary>
        /// Additive safety sweep on Game.FinalizeInit for old saves and externally injected pawns.
        /// Never clears entries already registered by PostLoadInit (such as souls nested inside
        /// Soul Stones or HediffComp_SpiritPossession containers).
        /// </summary>
        internal static void EnsureTopLevelPawns(Game game)
        {
            if (game == null) return;
            if (!ReferenceEquals(game, trackedGame))
            {
                trackedGame = game;
                markedIds.Clear();
            }
            var worldPawns = game.World?.worldPawns?.AllPawnsAliveOrDead;
            if (worldPawns != null)
            {
                for (int i = 0; i < worldPawns.Count; i++)
                {
                    Pawn p = worldPawns[i];
                    if (ClassIdentity.StoredComponent(p)?.SpiritRebirth != null)
                        markedIds.Add(p.thingIDNumber);
                }
            }
            var maps = game.Maps;
            if (maps == null) return;
            for (int m = 0; m < maps.Count; m++)
            {
                var pawns = maps[m]?.mapPawns?.AllPawns;
                if (pawns == null) continue;
                for (int i = 0; i < pawns.Count; i++)
                {
                    Pawn p = pawns[i];
                    if (ClassIdentity.StoredComponent(p)?.SpiritRebirth != null)
                        markedIds.Add(p.thingIDNumber);
                }
            }
            if (ClassProgressionFeature.Enabled)
            {
                if (worldPawns != null)
                {
                    for (int i = 0; i < worldPawns.Count; i++)
                    {
                        Pawn p = worldPawns[i];
                        if (p == null || !markedIds.Contains(p.thingIDNumber)) continue;
                        if (SpiritRebirthFormPolicy.IsSpawnedEthereal(p)) EnsureWorkDriverPatch();
                        if (SpiritRebirthRitualTransaction.IsPendingAccountingOwner(p) || MapComponent_SpiritCollapse.IsPendingAccountingOwner(p))
                            EnsurePendingAccountingPatches();
                    }
                }
                for (int m = 0; m < maps.Count; m++)
                {
                    var pawns = maps[m]?.mapPawns?.AllPawns;
                    if (pawns == null) continue;
                    for (int i = 0; i < pawns.Count; i++)
                    {
                        Pawn p = pawns[i];
                        if (p == null || !markedIds.Contains(p.thingIDNumber)) continue;
                        if (SpiritRebirthFormPolicy.IsSpawnedEthereal(p)) EnsureWorkDriverPatch();
                        if (SpiritRebirthRitualTransaction.IsPendingAccountingOwner(p) || MapComponent_SpiritCollapse.IsPendingAccountingOwner(p))
                            EnsurePendingAccountingPatches();
                    }
                }
            }
        }
    }
}
