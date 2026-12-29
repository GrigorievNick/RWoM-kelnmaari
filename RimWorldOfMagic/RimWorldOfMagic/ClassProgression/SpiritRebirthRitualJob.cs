using Verse;
using Verse.AI;
using System.Collections.Generic;
using System.Linq;
using RimWorld;

namespace TorannMagic.ClassProgression
{
    internal static class SpiritRebirthRitualJob
    {
        internal const string DefinitionName = "TM_SpiritRebirth";
        internal static IEnumerable<FloatMenuOption> Options(Pawn creator, Building_TMMagicCircle circle)
        {
            if (SpiritRebirthRitualEligibility.CreatorRejection(creator) != SpiritRebirthRitualRejection.None ||
                circle?.Spawned != true || circle.Map != creator.Map || circle.Faction != creator.Faction) yield break;
            var pending = creator.Map.mapPawns.AllPawnsSpawned.AsEnumerable();
            if (creator.carryTracker?.CarriedThing is Pawn carried) pending = pending.Append(carried);
            if (creator.inventory != null) pending = pending.Concat(creator.inventory.innerContainer.OfType<Pawn>());
            foreach (var original in pending.Distinct())
            {
                if (ClassIdentity.Component(original)?.SpiritRitual?.RecoveryCircle != circle ||
                    SpiritRebirthRecoveryJob.Create(creator, original) == null) continue;
                yield return new FloatMenuOption("TM_SpiritFinishRitual".Translate(original.LabelShortCap), () => {
                    var job = SpiritRebirthRecoveryJob.Create(creator, original);
                    if (job != null) creator.jobs.TryTakeOrderedJob(job, JobTag.Misc);
                });
            }
            foreach (var corpse in creator.Map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse).OfType<Corpse>())
            {
                if (Create(creator,circle,corpse) == null) continue;
                var label = "TM_SpiritBeginRitual".Translate(corpse.InnerPawn.LabelShortCap);
                if (!SpiritRebirthHealthPlan.TryInspect(corpse.InnerPawn, out _, out var nonTransferable, out var fatal))
                {
                    yield return new FloatMenuOption(fatal?.def != null
                        ? "TM_SpiritRitualUnsafeEffect".Translate(label, fatal.def.LabelCap).ToString() : label.ToString(), null);
                    continue;
                }
                var original = corpse.InnerPawn;
                var stripDefs = nonTransferable.Select(h => h.def.defName).Distinct().ToList();
                var stripLabels = nonTransferable
                    .Select(h => h.LabelCap.NullOrEmpty() ? h.def.LabelCap.ToString() : h.LabelCap.ToString())
                    .Distinct()
                    .ToList();
                void Order(bool confirmedNecromancy, bool confirmedStrip)
                {
                    if (corpse.InnerPawn != original) return;
                    var job = Create(creator,circle,corpse);
                    if (job == null) return;
                    if (confirmedNecromancy) SpiritNecromancyRenunciation.Confirm(job, original);
                    if (confirmedStrip) SpiritRebirthHediffConsent.Confirm(job, original, stripDefs);
                    else SpiritRebirthHediffConsent.Clear(original);
                    bool planOk = confirmedStrip
                        ? SpiritRebirthHealthPlan.TryPrepareConfirmed(original, stripDefs, out _, out _)
                        : SpiritRebirthHealthPlan.TryPrepare(original, out _, out _);
                    if (planOk && SpiritRebirthStaging.Discover(creator,job,circle,corpse) != null)
                        creator.jobs.TryTakeOrderedJob(job,JobTag.Misc);
                    else Messages.Message("TM_SpiritRitualUnreachable".Translate(), MessageTypeDefOf.RejectInput, false);
                }
                void ConfirmNecromancyThenOrder(bool confirmedStrip)
                {
                    if (SpiritNecromancyRenunciation.Required(original))
                        Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
                            "TM_SpiritRitualRenounceNecromancy".Translate(original.LabelShortCap), () => Order(true, confirmedStrip)));
                    else Order(false, confirmedStrip);
                }
                yield return new FloatMenuOption(label, () => {
                    if (stripDefs.Count > 0)
                    {
                        string listText = string.Join(", ", stripLabels);
                        Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
                            "TM_SpiritRitualConfirmStripHediffs".Translate(original.LabelShortCap, listText),
                            () => ConfirmNecromancyThenOrder(true)));
                    }
                    else ConfirmNecromancyThenOrder(false);
                });
            }
        }
        internal static Job Create(Pawn creator, Building_TMMagicCircle circle, Corpse corpse)
        {
            var def = DefDatabase<JobDef>.GetNamedSilentFail(DefinitionName);
            if (def?.driverClass != typeof(JobDriver_SpiritRebirth) || creator?.carryTracker?.CarriedThing != null
                || SpiritRebirthRitualEligibility.Rejection(creator, circle, corpse, corpse?.InnerPawn) != SpiritRebirthRitualRejection.None)
                return null;
            return JobMaker.MakeJob(def, circle, corpse);
        }
    }
}
